class Root {
  final int id;
  final int? number;
  final String? name;

  const Root({
    required this.id,
    this.number,
    this.name,
  });

  factory Root.fromJson(Map<String, dynamic> json) {
    return Root(
      id: json['id'] as int,
      number: json['number'] as int?,
      name: json['name'] as String?,
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'id': id,
      'number': number,
      'name': name,
    };
  }
}
