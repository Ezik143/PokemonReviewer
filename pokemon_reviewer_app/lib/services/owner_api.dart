import 'dart:convert';

import 'package:http/http.dart' as http;
import 'package:pokemon_reviewer_app/models/owner.dart';
import 'package:pokemon_reviewer_app/models/paged_result.dart';

class OwnerApi {
  Future<PagedResult<Owner>> fetchOwner({
    int pageNumber = 1,
    int pageSize = 10,
  }) async {
    final uri = Uri.parse('http://localhost:5109/api/Owner').replace(
      queryParameters: {'pageNumber': '$pageNumber', 'pageSize': '$pageSize'},
    );
    final response = await http.get(uri);

    if (response.statusCode == 200) {
      return PagedResult<Owner>.fromJson(
        jsonDecode(response.body) as Map<String, dynamic>,
        Owner.fromJson,
      );
    }

    throw Exception(
      'Failed to load Pokemon. Status code: ${response.statusCode}',
    );
  }
}
