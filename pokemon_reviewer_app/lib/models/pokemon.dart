class Pokemon {
  final int? id;
  final String name;
  final String picture;

  Pokemon({this.id, required this.name, required this.picture});

  factory Pokemon.fromJson(Map<String, dynamic> json) => Pokemon(
    id: (json['id'] as num).toInt(),
    name: json['name'] as String,
    picture: json['picture'] as String? ?? '',
  );
}
