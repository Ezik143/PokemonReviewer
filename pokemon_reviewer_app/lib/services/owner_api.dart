import 'dart:convert';

import 'package:http/http.dart' as http;
import 'package:pokemon_reviewer_app/models/owner.dart';

class OwnerApi {
  Future<List<Owner>> fetchOwner() async {
    final response = await http.get(
      Uri.parse('http://localhost:5109/api/Owner'),
    );

    if (response.statusCode == 200) {
      final data = jsonDecode(response.body) as List<dynamic>;
      return data
          .map((json) => Owner.fromJson(json as Map<String, dynamic>))
          .toList();
    }

    throw Exception(
      'Failed to load owners. Status code: ${response.statusCode}',
    );
  }
}
