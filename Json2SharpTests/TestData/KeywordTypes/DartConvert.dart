class Root {
  final String classValue;
  final String forValue;
  final String field1Number;

  const Root({
    required this.classValue,
    required this.forValue,
    required this.field1Number,
  });

  factory Root.fromJson(Map<String, dynamic> json) {
    return Root(
      classValue: json['class'] as String,
      forValue: json['for'] as String,
      field1Number: json['1_number'] as String,
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'class': classValue,
      'for': forValue,
      '1_number': field1Number,
    };
  }
}
