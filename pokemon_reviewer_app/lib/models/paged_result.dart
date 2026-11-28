class PagedResult<T> {
  final List<T> items;
  final int pageNumber;
  final int pageSize;
  final int totalCount;
  final int totalPages;
  final bool hasNextPage;
  final bool hasPreviousPage;

  const PagedResult({
    required this.items,
    required this.pageNumber,
    required this.pageSize,
    required this.totalCount,
    required this.totalPages,
    required this.hasNextPage,
    required this.hasPreviousPage,
  });

  factory PagedResult.fromJson(
    Map<String, dynamic> json,
    T Function(Map<String, dynamic>) parseItem,
  ) => PagedResult(
    items: (json['items'] as List<dynamic>)
        .map((e) => parseItem(e as Map<String, dynamic>))
        .toList(),
    pageNumber: (json['pageNumber'] as num).toInt(),
    pageSize: (json['pageSize'] as num).toInt(),
    totalCount: (json['totalCount'] as num).toInt(),
    totalPages: (json['totalPages'] as num).toInt(),
    hasNextPage: json['hasNextPage'] as bool,
    hasPreviousPage: json['hasPreviousPage'] as bool,
  );
}
