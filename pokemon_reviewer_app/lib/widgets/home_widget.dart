import 'package:flutter/material.dart';
import 'package:pokemon_reviewer_app/widgets/Owner/owner_widget.dart';
import 'package:pokemon_reviewer_app/widgets/Pokemon/pokemon_screen.dart';

class HomeWidget extends StatelessWidget {
  const HomeWidget({super.key});

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: Text("Pokemon Review"), centerTitle: true),
      body: Padding(
        padding: EdgeInsets.all(16),
        child: Center(
          child: Column(
            children: [
              SizedBox(
                height: 150,
                width: double.infinity,
                child: Card(
                  clipBehavior: Clip.antiAlias,
                  child: InkWell(
                    onTap: () {
                      Navigator.push(
                        context,
                        MaterialPageRoute(
                          builder: (context) => const PokemonScreen(),
                        ),
                      );
                    },
                    child: SizedBox(
                      width: double.infinity,
                      height: 140,
                      child: Center(
                        child: Text('Pokemons', textAlign: TextAlign.center),
                      ),
                    ),
                  ),
                ),
              ),
              SizedBox(
                height: 150,
                width: double.infinity,
                child: Card(
                  clipBehavior: Clip.antiAlias,
                  child: InkWell(
                    onTap: () {
                      Navigator.push(
                        context,
                        MaterialPageRoute(
                          builder: (context) => const OwnerWidget(),
                        ),
                      );
                    },
                    child: SizedBox(
                      width: double.infinity,
                      height: 140,
                      child: Center(
                        child: Text('Owners', textAlign: TextAlign.center),
                      ),
                    ),
                  ),
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }
}
