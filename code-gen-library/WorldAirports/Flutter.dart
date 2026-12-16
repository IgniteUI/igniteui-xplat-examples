//begin data
import 'dart:collection' show ListBase;
import './WorldFlights.dart';

/// The cities reached by the shared flight routes, with their connection counts.
class WorldAirports extends ListBase<FlightAirport?> {
  final List<FlightAirport?> _items = <FlightAirport?>[];

  @override
  int get length => _items.length;

  @override
  set length(int value) => _items.length = value;

  @override
  FlightAirport? operator [](int index) => _items[index];

  @override
  void operator []=(int index, FlightAirport? value) => _items[index] = value;

  @override
  void add(FlightAirport? element) => _items.add(element);

  WorldAirports() {
      _items.addAll(WorldFlightConnections.airports);
  }
}
//end data
