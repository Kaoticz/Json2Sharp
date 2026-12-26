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

  factory Root.fromJson(Map<String, dynamic> json) {
    return Root(
      nullThing: json['null_thing'],
      emptyThing: json['empty_thing'],
      thing: Thing.fromJson(json['thing'] as Map<String, dynamic>),
      simpleObject: SimpleObject.fromJson(json['simple_object'] as Map<String, dynamic>),
      nestedObject: NestedObject.fromJson(json['nested_object'] as Map<String, dynamic>),
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'null_thing': nullThing,
      'empty_thing': emptyThing,
      'thing': thing.toJson(),
      'simple_object': simpleObject.toJson(),
      'nested_object': nestedObject.toJson(),
    };
  }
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

  factory Thing.fromJson(Map<String, dynamic> json) {
    return Thing(
      text: json['text'] as String,
      number: json['number'] as int,
      intArray: (json['int_array'] as List<dynamic>).map((item) => item as int).toList(),
      propBaseColon: json['prop_base:colon'] as int,
      propCustomColon: PropCustomColon.fromJson(json['prop_custom:colon'] as Map<String, dynamic>),
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'text': text,
      'number': number,
      'int_array': intArray,
      'prop_base:colon': propBaseColon,
      'prop_custom:colon': propCustomColon.toJson(),
    };
  }
}

class PropCustomColon {
  final String blep;

  const PropCustomColon({
    required this.blep,
  });

  factory PropCustomColon.fromJson(Map<String, dynamic> json) {
    return PropCustomColon(
      blep: json['blep'] as String,
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'blep': blep,
    };
  }
}

class SimpleObject {
  final String text;

  const SimpleObject({
    required this.text,
  });

  factory SimpleObject.fromJson(Map<String, dynamic> json) {
    return SimpleObject(
      text: json['text'] as String,
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'text': text,
    };
  }
}

class NestedObject {
  final int id;
  final Data data;

  const NestedObject({
    required this.id,
    required this.data,
  });

  factory NestedObject.fromJson(Map<String, dynamic> json) {
    return NestedObject(
      id: json['id'] as int,
      data: Data.fromJson(json['data'] as Map<String, dynamic>),
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'id': id,
      'data': data.toJson(),
    };
  }
}

class Data {
  final String text;

  const Data({
    required this.text,
  });

  factory Data.fromJson(Map<String, dynamic> json) {
    return Data(
      text: json['text'] as String,
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'text': text,
    };
  }
}
