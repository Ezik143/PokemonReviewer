import 'dart:convert';

import 'package:http/http.dart' as http;
import 'package:pokemon_reviewer_app/models/paged_result.dart';
import 'package:pokemon_reviewer_app/models/pokemon.dart';

class PokemonApi {
  Future<PagedResult<Pokemon>> fetchPokemon({
    int pageNumber = 1,
    int pageSize = 10,
  }) async {
    final uri = Uri.parse('http://localhost:5109/api/Pokemon/pokemons').replace(
      queryParameters: {
        'pageNumber': '$pageNumber',
        'pageSize': '$pageSize',
      },
    );

    final response = await http.get(uri);

    if (response.statusCode == 200) {
      return PagedResult<Pokemon>.fromJson(
        jsonDecode(response.body) as Map<String, dynamic>,
        Pokemon.fromJson,
      );
    }

    throw Exception(
      'Failed to load Pokemon. Status code: ${response.statusCode}',
    );
  }
}
