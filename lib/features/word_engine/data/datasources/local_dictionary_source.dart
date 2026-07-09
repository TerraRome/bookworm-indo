import 'dart:convert';

import 'package:flutter/services.dart';

class LocalDictionarySource {
  Future<List<String>> loadWords(String assetPath) async {
    final json = await rootBundle.loadString(assetPath);
    final list = jsonDecode(json) as List<dynamic>;
    return list.cast<String>();
  }
}
