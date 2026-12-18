import 'package:flutter/material.dart';
import 'package:pokemon_reviewer_app/models/pokemon.dart';

class PokemonRatingWidget extends StatefulWidget {
  final Pokemon pokemon;
  const PokemonRatingWidget({super.key, required this.pokemon});

  @override
  State<PokemonRatingWidget> createState() => _PokemonRatingWidgetState();
}

class _PokemonRatingWidgetState extends State<PokemonRatingWidget> {
  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: Text(widget.pokemon.name), centerTitle: true),
      body: Center(
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.center,
          mainAxisAlignment: MainAxisAlignment.center,
          children: [
            _buildPokemonAvatar(widget.pokemon),
            Text(widget.pokemon.name),
          ],
        ),
      ),
    );
  }

  Widget _buildPokemonAvatar(Pokemon pokemon) {
    final fallback = CircleAvatar(child: Text('${pokemon.id}'));

    if (pokemon.picture.isEmpty) {
      return fallback;
    }

    return ClipOval(
      child: Image.network(
        pokemon.picture,
        width: 80,
        height: 80,
        fit: BoxFit.cover,
        errorBuilder: (context, error, stackTrace) => fallback,
      ),
    );
  }
}
