# Downstream sync runbook

The `Sync downstream pull requests` workflow
([`sync-downstream-prs.yml`](workflows/sync-downstream-prs.yml)) mirrors every same-repository
upstream pull request that changes emitted samples into peer pull requests in the downstream
sample repositories. Each downstream repository gets two peers: one against its **staging** base
(`vnext`, which deploys to the staging site) and one against its **production** base
(`master`/`main`, which deploys to production). Samples are promoted to production individually
instead of by merging the whole staging branch.

## Lifecycle

| Upstream PR state | Downstream effect |
| --- | --- |
| Open: opened, reopened, pushed to, or marked ready | Create or refresh the staging and production peers |
| Merged | Refresh the peers, then set the staging peers to auto-merge |
| Merged and labeled `promote-to-production` | Also set the production peers to auto-merge |
| `promote-to-production` removed after merging | Cancel the production peers' pending auto-merge |
| Labeled `no-downstream-sync` | Close all open peers and delete their branches; removing the label re-syncs |
| Closed without merging | Close all open peers and delete their branches |

Merging upstream means staging because a merged sample joins the upstream testing corpus. Production
waits for an explicit promotion, which can be added before or after the upstream merge but acts only
after it. Auto-merge uses squash, and downstream required checks and reviews still gate every
merge.

Each run reads the PR's current state and labels rather than acting only on its triggering event.
A run cancelled by a newer event is therefore always superseded by one that does the complete job.
A refresh that regenerates identical content does not push, so it does not re-run downstream
checks or dismiss approvals.

Peers use the branch `<upstream branch>--<base>` and the title `[xplat] <upstream title> (<base>)`,
and they link back to the upstream PR. Changes must be made upstream, because peers are overwritten
on every refresh. A status comment on the upstream PR lists every peer, its state, whether
auto-merge is on, and any failure. It is not posted for a PR without downstream changes.

**Scope.** Each matrix job runs `xplat-codegen impact`, which emits every sample at the upstream
merge-base and at the PR head and compares the output. Only samples whose emitted output differs
are exported downstream. A PR that edits one sample's JSON changes only that sample. A template,
generator, library, or `config.json` change re-exports whichever samples' output it actually
alters. A target with no differences gets no branch or PR, and any earlier peer for it is closed.

PRs from forks cannot read the App keys and are skipped.

## Targets

| Owner | Repository | Platform | Bases |
| --- | --- | --- | --- |
| `IgniteUI` | `igniteui-angular-examples` | Angular | `vnext`, `master` |
| `IgniteUI` | `igniteui-react-examples` | React | `vnext`, `master` |
| `IgniteUI` | `igniteui-wc-examples` | WebComponents | `vnext`, `master` |
| `IgniteUI` | `igniteui-blazor-examples` | Blazor | `vnext`, `master` |
| `Infragistics` | `winui-samples` | WinUI | `vnext`, `main` |
| `Infragistics` | `uno-samples` | Uno | `vnext`, `main` |

[`downstream-targets.json`](downstream-targets.json) is authoritative: the workflow matrix and the
status comment both read it. Update this table whenever it changes.

## Credentials

Each matrix job mints a short-lived installation token from an existing organization GitHub App.
The token is restricted to the one target repository and to `contents: write` and
`pull-requests: write`. Both App keys are organization Actions secrets that this repository can
already read.

| Target owner | App | Secrets |
| --- | --- | --- |
| `IgniteUI` | `IgniteUI-GitHub-app` (owned by IgniteUI) | `IGNITEUI_GITHUB_APP_ID`, `IGNITEUI_GITHUB_APP_PRIVATE_KEY` |
| `Infragistics` | `cross-org-github-app` | `INFRA_APP_ID`, `INFRA_APP_PRIVATE_KEY` |

`IgniteUI-GitHub-app` is not installed in the Infragistics organization, so the Infragistics targets
need `cross-org-github-app`.

The App installation must include the target repository. On 2026-12-04, a token probe minted write
tokens with these results:

| Repository | IgniteUI-GitHub-app | cross-org-github-app |
| --- | --- | --- |
| `igniteui-angular-examples` | yes | yes |
| `igniteui-react-examples` | yes | yes |
| `igniteui-wc-examples` | yes | yes |
| `igniteui-blazor-examples` | yes | no |
| `uno-samples` | no | yes |
| `winui-samples` | no | yes |

Each organization's owners control which repositories its installation covers:
**Organization settings > GitHub Apps > *App* > Configure > Repository access**. When adding a
target repository, add it to the installation of the App that the workflow uses for that owner.

## Repository settings for auto-merge

`gh pr merge --auto` merges immediately when nothing blocks a peer. When required checks or reviews
are pending, it needs the downstream repository's **Settings > General > Allow auto-merge**.
Without that setting, the run reports `enabling auto-merge failed` for that peer.

The IgniteUI repositories' `vnext` and `master` branches require an approving review, and the
React and Web Components branches also require `build`. The App cannot approve its own PRs, so each
peer still waits for one human approval. The status comment links to each peer for that click.

## Validate

Open a same-repository test PR that changes one sample's JSON, then:

1. Confirm that each target whose emitted output changes gets one peer per base, authored by the
   App bot, and that unaffected targets get no branch.
2. Push another commit and confirm that the same peers update instead of being duplicated.
3. Add `no-downstream-sync` and confirm that the peers close. Remove it and confirm that they
   come back.
4. Close the test PR without merging and confirm that the peers close and their branches are
   deleted. Reopen it, merge it, and confirm that the staging peers get auto-merge.
5. Add `promote-to-production` and confirm that the production peers get auto-merge. Remove it
   before they merge and confirm that auto-merge is cancelled.
6. Confirm that the status comment on the upstream PR reflects each step.

There is no manual dispatch: it would run PR code in the default branch's context (CodeQL
`actions/cache-poisoning`). To re-run a reconcile, add or remove any label on the upstream PR.
