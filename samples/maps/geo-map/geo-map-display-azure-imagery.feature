# Documentation: components/geo-map-display-azure-imagery.mdx.
# No key has been entered, so Azure is asked for nothing; the sidecar keeps the offline handler bound
# regardless. The style row changes only the overlay; the handler beside it puts dark grey under traffic
# and weather and satellite under everything else, and opens traffic on New York City and the rest on
# the United States. Applying an empty key leaves the configuration as it was.
Given the sample uses offline imagery responses from MapOfflineImageryResponse
Then the map named map will have background imagery of type AzureMapsImagery
And the map named map will have background imagery style Satellite
And the tile series named imagerySeries will have imagery style Satellite
And the map named map will fit geographic region -134.5, 16, 70, 37
When we choose 'Road' from the 'Imagery Style' row in the property editor panel
Then the tile series named imagerySeries will have imagery style Road
And the map named map will have background imagery style Satellite
And the map named map will fit geographic region -134.5, 16, 70, 37
When we choose 'TrafficDelayOverlay' from the 'Imagery Style' row in the property editor panel
Then the tile series named imagerySeries will have imagery style TrafficDelayOverlay
And the map named map will have background imagery style DarkGrey
And the map named map will fit geographic region -74.2591, 40.4774, 0.5587, 0.4402
When we choose 'WeatherRadarOverlay' from the 'Imagery Style' row in the property editor panel
Then the tile series named imagerySeries will have imagery style WeatherRadarOverlay
And the map named map will have background imagery style DarkGrey
And the map named map will fit geographic region -134.5, 16, 70, 37
When we click the 'Apply Key' row in the property editor panel
Then the map named map will have background imagery of type AzureMapsImagery
And the map named map will have background imagery style DarkGrey
And the tile series named imagerySeries will have imagery style WeatherRadarOverlay
