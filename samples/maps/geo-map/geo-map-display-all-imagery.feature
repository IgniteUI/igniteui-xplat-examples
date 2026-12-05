# Documentation: components/geo-map-resources-esri.mdx — selecting imagery providers.
# Azure styles serve nothing until a key is applied, so they assert configuration and zoom only.
Given the sample uses offline imagery responses from MapOfflineImageryResponse
Given the sample replaces event handler EditorChangeImagerySource with MapOfflineImagerySourceChanged
Then the map named map will have background imagery of type OpenStreetMapImagery
When we choose 'WorldStreetMap (ESRI)' from the 'Imagery Source' row in the property editor panel
Then the map named map will have background imagery of type ArcGISOnlineMapImagery
And the map named map will use background map server https://services.arcgisonline.com/ArcGIS/rest/services/World_Street_Map/MapServer
When we choose 'WorldTopographicMap (ESRI)' from the 'Imagery Source' row in the property editor panel
Then the map named map will use background map server https://services.arcgisonline.com/ArcGIS/rest/services/World_Topo_Map/MapServer
When we choose 'OpenStreetMaps' from the 'Imagery Source' row in the property editor panel
Then the map named map will have background imagery of type OpenStreetMapImagery
When we choose 'WorldOceansMap (ESRI)' from the 'Imagery Source' row in the property editor panel
Then the map named map will use background map server https://services.arcgisonline.com/ArcGIS/rest/services/Ocean/World_Ocean_Base/MapServer
When we choose 'AzureMaps Road' from the 'Imagery Source' row in the property editor panel
Then the map named map will have background imagery of type AzureMapsImagery
And the map named map will have background imagery style Road
And the map named map will fit geographic region -134.5, 16, 70, 37
When we choose 'AzureMaps TrafficDelayOverlay' from the 'Imagery Source' row in the property editor panel
Then the map named map will have background imagery style TrafficDelayOverlay
And the map named map will fit geographic region -74.2591, 40.4774, 0.5587, 0.4402
When we click the 'Apply Key' row in the property editor panel
Then the map named map will have background imagery of type AzureMapsImagery
And the map named map will have background imagery style TrafficDelayOverlay
