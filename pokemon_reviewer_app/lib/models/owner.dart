class Owner {
  final int? ownerId;
  final String firstName;
  final String lastName;
  final String gym;
  final int countryId;

  Owner({
    this.ownerId,
    required this.firstName,
    required this.lastName,
    required this.gym,
    required this.countryId,
  });

  factory Owner.fromJson(Map<String, dynamic> json) => Owner(
    ownerId: (json['id'] as num).toInt(),
    firstName: json['firstName'] as String? ?? '',
    lastName: json['lastName'] as String? ?? '',
    gym: json['gym'] as String? ?? '',
    countryId: (json['countryId'] as num).toInt(),
  );
}
