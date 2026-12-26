import 'package:json_annotation/json_annotation.dart';

part 'root.g.dart';

@JsonSerializable(explicitToJson: true)
class Root {
  @JsonKey(name: 'snake_case')
  final int snakeCase;

  @JsonKey(name: 'camelCase')
  final int camelCase;

  @JsonKey(name: 'PascalCase')
  final int pascalCase;

  @JsonKey(name: 'SCREAMINGCASE')
  final int screamingcase;

  @JsonKey(name: 'SCREAMING_SNAKE')
  final int screamingSnake;

  @JsonKey(name: 'kebab-case')
  final int kebabCase;

  @JsonKey(name: 'Pascal_Snake')
  final int pascalSnake;

  @JsonKey(name: 'snake_case:colon')
  final int snakeCaseColon;

  @JsonKey(name: 'camelCase:colon')
  final int camelCaseColon;

  @JsonKey(name: 'PascalCase:Colon')
  final int pascalCaseColon;

  @JsonKey(name: 'SCREAMINGCASE:COLON')
  final int screamingcaseColon;

  @JsonKey(name: 'SCREAMING_SNAKE:COLON')
  final int screamingSnakeColon;

  @JsonKey(name: 'kebab-case:colon')
  final int kebabCaseColon;

  @JsonKey(name: 'Pascal_Snake:Colon')
  final int pascalSnakeColon;

  @JsonKey(name: 'colon:object')
  final ColonObject colonObject;

  @JsonKey(name: 'snake.dot')
  final int snakeDot;

  @JsonKey(name: 'snake@at')
  final int snakeAt;

  @JsonKey(name: 'snake#hash')
  final int snakeHash;

  @JsonKey(name: 'snake\$dollar')
  final int snakeDollar;

  @JsonKey(name: 'snake%percentage')
  final int snakePercentage;

  @JsonKey(name: 'snake&ampersand')
  final int snakeAmpersand;

  @JsonKey(name: 'snake*asterisk')
  final int snakeAsterisk;

  @JsonKey(name: '1-weird-name')
  final String field1WeirdName;

  @JsonKey(name: 'class')
  final String classValue;

  @JsonKey(name: 'for')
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

  factory Root.fromJson(Map<String, dynamic> json) => _$RootFromJson(json);

  Map<String, dynamic> toJson() => _$RootToJson(this);
}

@JsonSerializable()
class ColonObject {
  @JsonKey(name: 'normal_prop')
  final int normalProp;

  @JsonKey(name: 'nested:colon')
  final int nestedColon;

  const ColonObject({
    required this.normalProp,
    required this.nestedColon,
  });

  factory ColonObject.fromJson(Map<String, dynamic> json) => _$ColonObjectFromJson(json);

  Map<String, dynamic> toJson() => _$ColonObjectToJson(this);
}
