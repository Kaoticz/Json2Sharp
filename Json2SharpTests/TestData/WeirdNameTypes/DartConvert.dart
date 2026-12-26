class Root {
  final int snakeCase;
  final int camelCase;
  final int pascalCase;
  final int screamingcase;
  final int screamingSnake;
  final int kebabCase;
  final int pascalSnake;
  final int snakeCaseColon;
  final int camelCaseColon;
  final int pascalCaseColon;
  final int screamingcaseColon;
  final int screamingSnakeColon;
  final int kebabCaseColon;
  final int pascalSnakeColon;
  final ColonObject colonObject;
  final int snakeDot;
  final int snakeAt;
  final int snakeHash;
  final int snakeDollar;
  final int snakePercentage;
  final int snakeAmpersand;
  final int snakeAsterisk;
  final String field1WeirdName;
  final String classValue;
  final String forValue;

  const Root({
    required this.snakeCase,
    required this.camelCase,
    required this.pascalCase,
    required this.screamingcase,
    required this.screamingSnake,
    required this.kebabCase,
    required this.pascalSnake,
    required this.snakeCaseColon,
    required this.camelCaseColon,
    required this.pascalCaseColon,
    required this.screamingcaseColon,
    required this.screamingSnakeColon,
    required this.kebabCaseColon,
    required this.pascalSnakeColon,
    required this.colonObject,
    required this.snakeDot,
    required this.snakeAt,
    required this.snakeHash,
    required this.snakeDollar,
    required this.snakePercentage,
    required this.snakeAmpersand,
    required this.snakeAsterisk,
    required this.field1WeirdName,
    required this.classValue,
    required this.forValue,
  });

  factory Root.fromJson(Map<String, dynamic> json) {
    return Root(
      snakeCase: json['snake_case'] as int,
      camelCase: json['camelCase'] as int,
      pascalCase: json['PascalCase'] as int,
      screamingcase: json['SCREAMINGCASE'] as int,
      screamingSnake: json['SCREAMING_SNAKE'] as int,
      kebabCase: json['kebab-case'] as int,
      pascalSnake: json['Pascal_Snake'] as int,
      snakeCaseColon: json['snake_case:colon'] as int,
      camelCaseColon: json['camelCase:colon'] as int,
      pascalCaseColon: json['PascalCase:Colon'] as int,
      screamingcaseColon: json['SCREAMINGCASE:COLON'] as int,
      screamingSnakeColon: json['SCREAMING_SNAKE:COLON'] as int,
      kebabCaseColon: json['kebab-case:colon'] as int,
      pascalSnakeColon: json['Pascal_Snake:Colon'] as int,
      colonObject: ColonObject.fromJson(json['colon:object'] as Map<String, dynamic>),
      snakeDot: json['snake.dot'] as int,
      snakeAt: json['snake@at'] as int,
      snakeHash: json['snake#hash'] as int,
      snakeDollar: json['snake\$dollar'] as int,
      snakePercentage: json['snake%percentage'] as int,
      snakeAmpersand: json['snake&ampersand'] as int,
      snakeAsterisk: json['snake*asterisk'] as int,
      field1WeirdName: json['1-weird-name'] as String,
      classValue: json['class'] as String,
      forValue: json['for'] as String,
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'snake_case': snakeCase,
      'camelCase': camelCase,
      'PascalCase': pascalCase,
      'SCREAMINGCASE': screamingcase,
      'SCREAMING_SNAKE': screamingSnake,
      'kebab-case': kebabCase,
      'Pascal_Snake': pascalSnake,
      'snake_case:colon': snakeCaseColon,
      'camelCase:colon': camelCaseColon,
      'PascalCase:Colon': pascalCaseColon,
      'SCREAMINGCASE:COLON': screamingcaseColon,
      'SCREAMING_SNAKE:COLON': screamingSnakeColon,
      'kebab-case:colon': kebabCaseColon,
      'Pascal_Snake:Colon': pascalSnakeColon,
      'colon:object': colonObject.toJson(),
      'snake.dot': snakeDot,
      'snake@at': snakeAt,
      'snake#hash': snakeHash,
      'snake\$dollar': snakeDollar,
      'snake%percentage': snakePercentage,
      'snake&ampersand': snakeAmpersand,
      'snake*asterisk': snakeAsterisk,
      '1-weird-name': field1WeirdName,
      'class': classValue,
      'for': forValue,
    };
  }
}

class ColonObject {
  final int normalProp;
  final int nestedColon;

  const ColonObject({
    required this.normalProp,
    required this.nestedColon,
  });

  factory ColonObject.fromJson(Map<String, dynamic> json) {
    return ColonObject(
      normalProp: json['normal_prop'] as int,
      nestedColon: json['nested:colon'] as int,
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'normal_prop': normalProp,
      'nested:colon': nestedColon,
    };
  }
}
