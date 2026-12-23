//begin imports
import 'dart:async';
import 'dart:math' as math;
import 'package:igniteui_flutter_core/src/ArrayList.dart';
import 'package:igniteui_flutter_core/src/ListSortDirection.dart';
import 'package:igniteui_flutter_grid/src/igf-data-grid.dart';
import 'package:igniteui_flutter_grid/src/ColumnSortDescription.dart' show ColumnSortDescription;
import 'package:igniteui_flutter_grid/src/igf-column-sort-description.dart' show IgfColumnSortDescriptionState;
import 'package:igniteui_flutter_grid/src/igf-column-group-description.dart';
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description.dart';
import 'package:igniteui_flutter_library/PortfolioData.dart';
import 'package:igniteui_flutter_library/DataGridSampleCells.dart';
//end imports

//begin supportingTypes
abstract class DataGridLiveState {
  static final _states = Expando<DataGridLiveSettings>('live grid sample');
  /// The live settings of the given grid: the handler that asks has the grid.
  static DataGridLiveSettings of(IgfDataGridState grid) {
    return _states[grid] ??= DataGridLiveSettings(grid);
  }
}

class DataGridLiveSettings {
  DataGridLiveSettings(this.grid);
  final IgfDataGridState grid;
  final math.Random _random = math.Random();
  Timer? _timer;
  bool useHeat = true;
  bool useRowGrouping = true;
  bool running = false;
  IgfPropertyEditorPropertyDescriptionState? _allPricesEditor;
  IgfPropertyEditorPropertyDescriptionState? _somePricesEditor;
  bool updatingAll = false;
  int frequency = 1000;

  void group(bool enabled) {
    useRowGrouping = enabled;
    final groups = grid.groupDescriptions!;
    groups.clearCollection();
    if (enabled) {
      for (final field in const ['Category', 'Type', 'Contract']) {
        final description = IgfColumnGroupDescriptionState()
          ..field = field
          ..sortDirection = ListSortDirection.descending;
        groups.addCollectionItem(description.i_IgfColumnGroupDescription);
      }
    }
  }

  void toggleHeat(bool enabled) {
    useHeat = enabled;
    grid.invalidateVisibleRows();
  }

  void _label(IgfPropertyEditorPropertyDescriptionState? editor, String label) {
    editor?.primitiveValue = label;
  }

  /// Starts or stops the updates. The handler that toggles them has the two buttons, which say
  /// which updates are running.
  void toggle(bool all, IgfPropertyEditorPropertyDescriptionState? allPricesEditor,
      IgfPropertyEditorPropertyDescriptionState? somePricesEditor) {
    _allPricesEditor = allPricesEditor;
    _somePricesEditor = somePricesEditor;
    if (running && updatingAll != all) return;
    if (running) {
      stop();
    } else {
      updatingAll = all;
      running = true;
      _label(all ? _allPricesEditor : _somePricesEditor,
          all ? 'Stop All Prices' : 'Stop Prices');
      var wasMounted = grid.mounted;
      _timer = Timer.periodic(Duration(milliseconds: frequency), (_) {
        if (wasMounted && !grid.mounted) {
          stop(updateLabels: false);
          return;
        }
        wasMounted = wasMounted || grid.mounted;
        _tick();
      });
    }
  }

  void stop({bool updateLabels = true}) {
    _timer?.cancel();
    _timer = null;
    running = false;
    if (updateLabels) {
      _label(_allPricesEditor, 'Live All Prices');
      _label(_somePricesEditor, 'Live Prices');
    }
  }

  void _tick() {
    final source = grid.dataSource;
    final List<Object?> rows;
    if (source is ArrayList) {
      rows = source.asArray().cast<Object?>();
    } else if (source is List) {
      rows = source.cast<Object?>();
    } else {
      throw StateError('Unsupported live grid data source: ${source.runtimeType}');
    }
    if (rows.isEmpty) return;
    final selected = <int>{};
    if (!updatingAll) {
      final count = rows.length < 3 ? rows.length : 2 + _random.nextInt(rows.length - 2);
      while (selected.length < count) selected.add(_random.nextInt(rows.length));
    }
    final sorts = grid.sortDescriptions!;
    var sortingPrices = false;
    for (var i = 0; i < sorts.getCollectionCount(); i++) {
      final item = sorts.getCollectionItem(i) as ColumnSortDescription;
        final description = item.externalObject as IgfColumnSortDescriptionState? ??
            (IgfColumnSortDescriptionState()..i_provideImplementation(item));
        final field = description.field ?? '';
      sortingPrices = sortingPrices || field == 'Price' || field.contains('Change');
    }
    for (var i = 0; i < rows.length; i++) {
      final item = rows[i]!;
      if (updatingAll || selected.contains(i)) {
        if (sortingPrices && !updatingAll) grid.notifyRemoveItem(i, item);
        final change = PortfolioDataRandomizer.getPriceChange(DataGridSampleCells.number(item, 'Price'));
        DataGridSampleCells.setValue(item, 'Price', change.newPrice);
        DataGridSampleCells.setValue(item, 'Change', change.byAmount);
        DataGridSampleCells.setValue(item, 'ChangePercent', change.percentage);
        DataGridSampleCells.setValue(item, 'PriceHeat', useHeat ? (change.byAmount >= 0 ? 1.0 : -1.0) : 0.0);
        if (!updatingAll) {
          if (sortingPrices) {
            grid.notifyInsertItem(i, item);
          } else {
            grid.notifySetItem(i, item, item);
          }
        }
      } else {
        final oldHeat = DataGridSampleCells.number(item, 'PriceHeat');
        final heat = !useHeat ? 0.0 : oldHeat > 0 ? math.max(0.0, oldHeat - .06) : math.min(0.0, oldHeat + .06);
        DataGridSampleCells.setValue(item, 'PriceHeat', heat);
      }
    }
    if (updatingAll) grid.notifyClearItems();
    grid.invalidateVisibleRows();
  }
}
//end supportingTypes
