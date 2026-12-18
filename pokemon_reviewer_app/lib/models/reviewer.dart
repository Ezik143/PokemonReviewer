class Reviewer {
  final int? id;
  final String firstName;
  final String lastName;

  Reviewer({this.id, required this.firstName, required this.lastName});

  factory Reviewer.fromJson(Map<String, dynamic> json) => Reviewer(
    id: (json['id'] as num).toInt(),
    firstName: json['firstName'] as String,
    lastName: json['lastName'] as String,
  );
}
