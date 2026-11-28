import 'package:flutter/material.dart';
import 'package:pokemon_reviewer_app/models/owner.dart';
import 'package:pokemon_reviewer_app/services/owner_api.dart';

class OwnerWidget extends StatefulWidget {
  const OwnerWidget({super.key});

  @override
  State<OwnerWidget> createState() => _OwnerWidgetState();
}

class _OwnerWidgetState extends State<OwnerWidget> {
  late Future<List<Owner>> futureOwners;

  final OwnerApi ownerApi = OwnerApi();

  @override
  void initState() {
    super.initState();
    futureOwners = OwnerApi().fetchOwner();
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: Text('Owners'), centerTitle: true),
      body: Padding(
        padding: EdgeInsetsGeometry.all(18),
        child: FutureBuilder<List<Owner>>(
          future: futureOwners,
          builder: (context, snapshot) {
            if (snapshot.hasData) {
              final owners = snapshot.data!;

              return ListView.builder(
                itemCount: owners.length,
                itemBuilder: (BuildContext context, int index) {
                  final owner = owners[index];
                  return Card(
                    margin: EdgeInsets.symmetric(vertical: 6, horizontal: 4),
                    child: Padding(
                      padding: EdgeInsets.all(12),
                      child: Row(
                        children: [
                          CircleAvatar(child: Text('${owner.ownerId}')),
                          SizedBox(width: 12),
                          Expanded(
                            child: Text(
                              '${owner.firstName} ${owner.lastName}',
                              style: TextStyle(fontSize: 18),
                            ),
                          ),
                        ],
                      ),
                    ),
                  );
                },
              );
            }

            if (snapshot.hasError) {
              return Center(child: Text('Error: ${snapshot.error}'));
            }

            return Center(child: CircularProgressIndicator());
          },
        ),
      ),
    );
  }
}
