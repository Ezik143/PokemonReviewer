import 'package:flutter/material.dart';
import 'package:pokemon_reviewer_app/models/pokemon.dart';
import 'package:pokemon_reviewer_app/services/pokemon_api.dart';
import 'package:pokemon_reviewer_app/widgets/Pokemon/pokemon_rating_widget.dart';

class PokemonScreen extends StatefulWidget {
  const PokemonScreen({super.key});

  @override
  State<PokemonScreen> createState() => _PokemonScreenState();
}

class _PokemonScreenState extends State<PokemonScreen> {
  static const int _pageSize = 10;

  final PokemonApi pokemonApi = PokemonApi();

  List<Pokemon> _items = [];
  int _pageNumber = 1;
  int _totalPages = 1;
  bool _isLoading = false;
  String? _error;

  @override
  void initState() {
    super.initState();
    _loadPage(1);
  }

  Future<void> _loadPage(int page) async {
    setState(() {
      _isLoading = true;
      _error = null;
    });

    try {
      final result = await pokemonApi.fetchPokemon(
        pageNumber: page,
        pageSize: _pageSize,
      );

      if (!mounted) return;

      setState(() {
        _items = result.items;
        _pageNumber = result.pageNumber;
        _totalPages = result.totalPages < 1 ? 1 : result.totalPages;
        _isLoading = false;
      });
    } catch (e) {
      if (!mounted) return;

      setState(() {
        _error = e.toString();
        _isLoading = false;
      });
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text('Pokémon List'), centerTitle: true),
      body: Padding(
        padding: const EdgeInsets.all(8.0),
        child: Column(
          children: [
            if (_isLoading && _items.isNotEmpty)
              const LinearProgressIndicator(),
            Expanded(child: _buildBody()),
            _buildPager(),
          ],
        ),
      ),
    );
  }

  Widget _buildBody() {
    if (_isLoading && _items.isEmpty) {
      return const Center(child: CircularProgressIndicator());
    }

    if (_error != null && _items.isEmpty) {
      return Center(
        child: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            Text('Error: $_error', textAlign: TextAlign.center),
            const SizedBox(height: 12),
            ElevatedButton(
              onPressed: () => _loadPage(_pageNumber),
              child: const Text('Retry'),
            ),
          ],
        ),
      );
    }

    if (_items.isEmpty) {
      return const Center(child: Text('No Pokémon on this page.'));
    }

    return ListView.builder(
      itemCount: _items.length,
      itemBuilder: (context, index) {
        final pokemon = _items[index];

        return InkWell(
          onTap: () {
            Navigator.push(
              context,
              MaterialPageRoute(
                builder: (context) {
                  return PokemonRatingWidget(pokemon: pokemon);
                },
              ),
            );
          },
          child: SizedBox(
            height: 200,
            child: Card(
              margin: const EdgeInsets.symmetric(vertical: 8, horizontal: 8),
              child: Padding(
                padding: const EdgeInsets.all(15),
                child: Column(
                  children: [
                    const SizedBox(width: 30),
                    _buildPokemonAvatar(pokemon),
                    const SizedBox(width: 12),
                    Expanded(
                      child: Text(
                        pokemon.name,
                        style: const TextStyle(fontSize: 18),
                      ),
                    ),
                  ],
                ),
              ),
            ),
          ),
        );
      },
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

  Widget _buildPager() {
    return Padding(
      padding: const EdgeInsets.symmetric(vertical: 8),
      child: Row(
        mainAxisAlignment: MainAxisAlignment.center,
        children: [
          IconButton(
            icon: const Icon(Icons.chevron_left),
            tooltip: 'Previous page',
            onPressed: (_pageNumber > 1 && !_isLoading)
                ? () => _loadPage(_pageNumber - 1)
                : null,
          ),
          Text('Page $_pageNumber of $_totalPages'),
          IconButton(
            icon: const Icon(Icons.chevron_right),
            tooltip: 'Next page',
            onPressed: (_pageNumber < _totalPages && !_isLoading)
                ? () => _loadPage(_pageNumber + 1)
                : null,
          ),
        ],
      ),
    );
  }
}
