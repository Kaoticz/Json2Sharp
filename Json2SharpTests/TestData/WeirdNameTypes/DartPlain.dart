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
}

class ColonObject {
  final int normalProp;
  final int nestedColon;

  const ColonObject({
    required this.normalProp,
    required this.nestedColon,
  });
}
