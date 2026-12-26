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
}

class prop_custom_colon {
  final String blep;

  const prop_custom_colon({
    required this.blep,
  });
}
