import 'package:flutter/material.dart';
import 'package:pokemon_reviewer_app/models/owner.dart';
import 'package:pokemon_reviewer_app/services/owner_api.dart';

class OwnerWidget extends StatefulWidget {
  const OwnerWidget({super.key});

  @override
  State<OwnerWidget> createState() => _OwnerWidgetState();
}

class _OwnerWidgetState extends State<OwnerWidget> {
  static const int _pageSize = 10;

  final OwnerApi ownerApi = OwnerApi();

  List<Owner> _items = [];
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
      final result = await ownerApi.fetchOwner(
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
      appBar: AppBar(title: Text('Owners'), centerTitle: true),
      body: Padding(
        padding: EdgeInsets.all(8.0),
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
      return Center(child: CircularProgressIndicator());
    }

    if (_error != null && _items.isEmpty) {
      return Center(
        child: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            Text('Error ${_error}', textAlign: TextAlign.center),
            SizedBox(height: 12),
            ElevatedButton(
              onPressed: () {
                _loadPage(_pageNumber);
              },
              child: Text('Retry'),
            ),
          ],
        ),
      );
    }

    if (_items.isEmpty) {
      return Center(child: Text('No owner on this page'));
    }
    return ListView.builder(
      itemCount: _items.length,
      itemBuilder: (context, index) {
        final owner = _items[index];

        return Card(
          margin: const EdgeInsets.symmetric(vertical: 6, horizontal: 4),
          child: Padding(
            padding: const EdgeInsets.all(12),
            child: Row(
              children: [
                CircleAvatar(child: Text('${owner.ownerId}')),
                const SizedBox(width: 12),
                Expanded(
                  child: Text(
                    "${owner.firstName} ${owner.lastName}",
                    style: const TextStyle(fontSize: 18),
                  ),
                ),
              ],
            ),
          ),
        );
      },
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
