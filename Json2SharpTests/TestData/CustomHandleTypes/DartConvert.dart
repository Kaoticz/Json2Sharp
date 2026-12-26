class custom_handle_types {
  final String id;
  final DateTime date;
  final String duration;
  final Object? nullThing;
  final Object? emptyThing;
  final List<thing> thing2;

  const custom_handle_types({
    required this.id,
    required this.date,
    required this.duration,
    required this.nullThing,
    required this.emptyThing,
    required this.thing2,
  });

  factory custom_handle_types.fromJson(Map<String, dynamic> json) {
    return custom_handle_types(
      id: json['id'] as String,
      date: DateTime.parse(json['date'] as String),
      duration: json['duration'] as String,
      nullThing: json['null_thing'],
      emptyThing: json['empty_thing'],
      thing2: (json['thing'] as List<dynamic>).map((item) => thing.fromJson(item as Map<String, dynamic>)).toList(),
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'id': id,
      'date': date.toIso8601String(),
      'duration': duration,
      'null_thing': nullThing,
      'empty_thing': emptyThing,
      'thing': thing2.map((item) => item.toJson()).toList(),
    };
  }
}

class thing {
  final String text;
  final int number;
  final List<int> intArray;
  final int propBaseColon;
  final prop_custom_colon propCustomColon;

  const thing({
    required this.text,
    required this.number,
    required this.intArray,
    required this.propBaseColon,
    required this.propCustomColon,
  });

  factory thing.fromJson(Map<String, dynamic> json) {
    return thing(
      text: json['text'] as String,
      number: json['number'] as int,
      intArray: (json['int_array'] as List<dynamic>).map((item) => item as int).toList(),
      propBaseColon: json['prop_base:colon'] as int,
      propCustomColon: prop_custom_colon.fromJson(json['prop_custom:colon'] as Map<String, dynamic>),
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

class prop_custom_colon {
  final String blep;

  const prop_custom_colon({
    required this.blep,
  });

  factory prop_custom_colon.fromJson(Map<String, dynamic> json) {
    return prop_custom_colon(
      blep: json['blep'] as String,
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'blep': blep,
    };
  }
}
