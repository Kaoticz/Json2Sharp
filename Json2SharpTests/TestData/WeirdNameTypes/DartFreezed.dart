import 'package:freezed_annotation/freezed_annotation.dart';

part 'root.freezed.dart';
part 'root.g.dart';

@freezed
@JsonSerializable(explicitToJson: true)
class const Root({
  @JsonKey(name: 'snake_case') required final int snakeCase,
  @JsonKey(name: 'camelCase') required final int camelCase,
  @JsonKey(name: 'PascalCase') required final int pascalCase,
  @JsonKey(name: 'SCREAMINGCASE') required final int screamingcase,
  @JsonKey(name: 'SCREAMING_SNAKE') required final int screamingSnake,
  @JsonKey(name: 'kebab-case') required final int kebabCase,
  @JsonKey(name: 'Pascal_Snake') required final int pascalSnake,
  @JsonKey(name: 'snake_case:colon') required final int snakeCaseColon,
  @JsonKey(name: 'camelCase:colon') required final int camelCaseColon,
  @JsonKey(name: 'PascalCase:Colon') required final int pascalCaseColon,
  @JsonKey(name: 'SCREAMINGCASE:COLON') required final int screamingcaseColon,
  @JsonKey(name: 'SCREAMING_SNAKE:COLON') required final int screamingSnakeColon,
  @JsonKey(name: 'kebab-case:colon') required final int kebabCaseColon,
  @JsonKey(name: 'Pascal_Snake:Colon') required final int pascalSnakeColon,
  @JsonKey(name: 'colon:object') required final ColonObject colonObject,
  @JsonKey(name: 'snake.dot') required final int snakeDot,
  @JsonKey(name: 'snake@at') required final int snakeAt,
  @JsonKey(name: 'snake#hash') required final int snakeHash,
  @JsonKey(name: 'snake\$dollar') required final int snakeDollar,
  @JsonKey(name: 'snake%percentage') required final int snakePercentage,
  @JsonKey(name: 'snake&ampersand') required final int snakeAmpersand,
  @JsonKey(name: 'snake*asterisk') required final int snakeAsterisk,
  @JsonKey(name: '1-weird-name') required final String field1WeirdName,
  @JsonKey(name: 'class') required final String classValue,
  @JsonKey(name: 'for') required final String forValue,
}) with _$Root {
  factory Root.fromJson(Map<String, dynamic> json) => _$RootFromJson(json);

  Map<String, dynamic> toJson() => _$RootToJson(this);
}

@freezed
@JsonSerializable()
class const ColonObject({
  @JsonKey(name: 'normal_prop') required final int normalProp,
  @JsonKey(name: 'nested:colon') required final int nestedColon,
}) with _$ColonObject {
  factory ColonObject.fromJson(Map<String, dynamic> json) => _$ColonObjectFromJson(json);

  Map<String, dynamic> toJson() => _$ColonObjectToJson(this);
}
