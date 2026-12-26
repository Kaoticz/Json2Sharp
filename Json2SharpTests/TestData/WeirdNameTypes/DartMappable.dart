import 'package:dart_mappable/dart_mappable.dart';

part 'root.mapper.dart';

@MappableClass()
class Root with RootMappable {
  @MappableField(key: 'snake_case')
  final int snakeCase;

  @MappableField(key: 'camelCase')
  final int camelCase;

  @MappableField(key: 'PascalCase')
  final int pascalCase;

  @MappableField(key: 'SCREAMINGCASE')
  final int screamingcase;

  @MappableField(key: 'SCREAMING_SNAKE')
  final int screamingSnake;

  @MappableField(key: 'kebab-case')
  final int kebabCase;

  @MappableField(key: 'Pascal_Snake')
  final int pascalSnake;

  @MappableField(key: 'snake_case:colon')
  final int snakeCaseColon;

  @MappableField(key: 'camelCase:colon')
  final int camelCaseColon;

  @MappableField(key: 'PascalCase:Colon')
  final int pascalCaseColon;

  @MappableField(key: 'SCREAMINGCASE:COLON')
  final int screamingcaseColon;

  @MappableField(key: 'SCREAMING_SNAKE:COLON')
  final int screamingSnakeColon;

  @MappableField(key: 'kebab-case:colon')
  final int kebabCaseColon;

  @MappableField(key: 'Pascal_Snake:Colon')
  final int pascalSnakeColon;

  @MappableField(key: 'colon:object')
  final ColonObject colonObject;

  @MappableField(key: 'snake.dot')
  final int snakeDot;

  @MappableField(key: 'snake@at')
  final int snakeAt;

  @MappableField(key: 'snake#hash')
  final int snakeHash;

  @MappableField(key: 'snake\$dollar')
  final int snakeDollar;

  @MappableField(key: 'snake%percentage')
  final int snakePercentage;

  @MappableField(key: 'snake&ampersand')
  final int snakeAmpersand;

  @MappableField(key: 'snake*asterisk')
  final int snakeAsterisk;

  @MappableField(key: '1-weird-name')
  final String field1WeirdName;

  @MappableField(key: 'class')
  final String classValue;

  @MappableField(key: 'for')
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
}

@MappableClass()
class ColonObject with ColonObjectMappable {
  @MappableField(key: 'normal_prop')
  final int normalProp;

  @MappableField(key: 'nested:colon')
  final int nestedColon;

  const ColonObject({
    required this.normalProp,
    required this.nestedColon,
  });
}
