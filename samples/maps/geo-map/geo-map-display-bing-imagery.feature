# Docs: igniteui-documentation/docs/xplat/src/content/en/components/geo-map-display-bing-imagery.mdx
# Compare aerial imagery with road imagery. These assertions read the live imagery instances. No
# Enterprise key has been entered, so Bing is asked for nothing; the sidecar keeps the offline handler
# bound regardless. Applying an empty key leaves both maps' imagery as it was.
Given the sample uses offline imagery responses from MapOfflineImageryResponse
Then the map named aerialMap will have background imagery of type BingMapsMapImagery
Then the map named aerialMap will have background imagery style AerialWithLabels
Then the map named roadMap will have background imagery of type BingMapsMapImagery
Then the map named roadMap will have background imagery style Road
When we click the 'Apply Key' row in the property editor panel
Then the map named aerialMap will have background imagery style AerialWithLabels
And the map named roadMap will have background imagery style Road
When we remove background imagery from the map named roadMap
Then the map named roadMap will have background imagery of type None
And the map named aerialMap will have background imagery style AerialWithLabels
When we restore background imagery on the map named roadMap
Then the map named roadMap will have background imagery of type BingMapsMapImagery
And the map named roadMap will have background imagery style Road
