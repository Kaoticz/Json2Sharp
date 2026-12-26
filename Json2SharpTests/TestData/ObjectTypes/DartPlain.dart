class Root {
  final Object? nullThing;
  final Object? emptyThing;
  final Thing thing;
  final SimpleObject simpleObject;
  final NestedObject nestedObject;

  const Root({
    required this.nullThing,
    required this.emptyThing,
    required this.thing,
    required this.simpleObject,
    required this.nestedObject,
  });
}

class Thing {
  final String text;
  final int number;
  final List<int> intArray;
  final int propBaseColon;
  final PropCustomColon propCustomColon;

  const Thing({
    required this.text,
    required this.number,
    required this.intArray,
    required this.propBaseColon,
    required this.propCustomColon,
  });
}

class PropCustomColon {
  final String blep;

  const PropCustomColon({
    required this.blep,
  });
}

class SimpleObject {
  final String text;

  const SimpleObject({
    required this.text,
  });
}

class NestedObject {
  final int id;
  final Data data;

  const NestedObject({
    required this.id,
    required this.data,
  });
}

class Data {
  final String text;

  const Data({
    required this.text,
  });
}
