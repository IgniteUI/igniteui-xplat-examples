//begin async data
import 'dart:collection' show ListBase;
import 'dart:async';
import 'dart:convert';
import 'dart:io';
import 'package:igniteui_flutter_core/src/reflection.dart' show IReflectableData;
import 'package:igniteui_flutter_core/src/type.dart' show Double_$type, String_$type, TypeInfo;

// The keys stay as the C# and TypeScript spell them: a data item defined in
// code keeps its own casing across platforms, and these are the names the
// member paths in the descriptions ask for. Here they are also the keys the
// fetched JSON carries, so the two line up. Each is answered camel cased too,
// as the Flutter sample asks for it (a member path is camel cased on Flutter,
// as on the web) and as a data item the sample writes out answers it.
class FinancialDataDetails implements IReflectableData {
    String? category = null;
    String? type = null;
    double spread = 0;
    double open = 0;
    double price = 0;
    double buy = 0;
    double sell = 0;
    double change = 0;
    double changePercent = 0;
    double volume = 0;
    double high = 0;
    double low = 0;
    double yearlyHigh = 0;
    double yearlyLow = 0;
    double yearlyStart = 0;
    double yearlyChange = 0;
    String? settlement = null;
    String? contract = null;
    String? region = null;
    String? country = null;
    String? risk = null;
    String? sector = null;
    String? currency = null;
    String? security = null;
    String? issuer = null;
    String? maturity = null;
    String? indGroup = null;
    String? indSector = null;
    String? indCategory = null;
    String? cpnTyp = null;
    String? cpn = null;
    double krd3YR = 0;
    double krd5YR = 0;
    double krd1YR = 0;
    double zvSpread = 0;
    double id = 0;


    static final Map<String, TypeInfo?> _propertyTypes = {
        "Category": String_$type,
        "Type": String_$type,
        "Spread": Double_$type,
        "Open": Double_$type,
        "Price": Double_$type,
        "Buy": Double_$type,
        "Sell": Double_$type,
        "Change": Double_$type,
        "ChangePercent": Double_$type,
        "Volume": Double_$type,
        "High": Double_$type,
        "Low": Double_$type,
        "YearlyHigh": Double_$type,
        "YearlyLow": Double_$type,
        "YearlyStart": Double_$type,
        "YearlyChange": Double_$type,
        "Settlement": String_$type,
        "Contract": String_$type,
        "Region": String_$type,
        "Country": String_$type,
        "Risk": String_$type,
        "Sector": String_$type,
        "Currency": String_$type,
        "Security": String_$type,
        "Issuer": String_$type,
        "Maturity": String_$type,
        "IndGroup": String_$type,
        "IndSector": String_$type,
        "IndCategory": String_$type,
        "CpnTyp": String_$type,
        "Cpn": String_$type,
        "KRD_3YR": Double_$type,
        "KRD_5YR": Double_$type,
        "KRD_1YR": Double_$type,
        "ZV_SPREAD": Double_$type,
        "ID": Double_$type,
    };
    Map<String, TypeInfo?> get propertyTypes => _propertyTypes;

    Object? getValue(String? propertyName) {
        switch (propertyName) {
            case "Category":
            case "category":
                return this.category;
            case "Type":
            case "type":
                return this.type;
            case "Spread":
            case "spread":
                return this.spread;
            case "Open":
            case "open":
                return this.open;
            case "Price":
            case "price":
                return this.price;
            case "Buy":
            case "buy":
                return this.buy;
            case "Sell":
            case "sell":
                return this.sell;
            case "Change":
            case "change":
                return this.change;
            case "ChangePercent":
            case "changePercent":
                return this.changePercent;
            case "Volume":
            case "volume":
                return this.volume;
            case "High":
            case "high":
                return this.high;
            case "Low":
            case "low":
                return this.low;
            case "YearlyHigh":
            case "yearlyHigh":
                return this.yearlyHigh;
            case "YearlyLow":
            case "yearlyLow":
                return this.yearlyLow;
            case "YearlyStart":
            case "yearlyStart":
                return this.yearlyStart;
            case "YearlyChange":
            case "yearlyChange":
                return this.yearlyChange;
            case "Settlement":
            case "settlement":
                return this.settlement;
            case "Contract":
            case "contract":
                return this.contract;
            case "Region":
            case "region":
                return this.region;
            case "Country":
            case "country":
                return this.country;
            case "Risk":
            case "risk":
                return this.risk;
            case "Sector":
            case "sector":
                return this.sector;
            case "Currency":
            case "currency":
                return this.currency;
            case "Security":
            case "security":
                return this.security;
            case "Issuer":
            case "issuer":
                return this.issuer;
            case "Maturity":
            case "maturity":
                return this.maturity;
            case "IndGroup":
            case "indGroup":
                return this.indGroup;
            case "IndSector":
            case "indSector":
                return this.indSector;
            case "IndCategory":
            case "indCategory":
                return this.indCategory;
            case "CpnTyp":
            case "cpnTyp":
                return this.cpnTyp;
            case "Cpn":
            case "cpn":
                return this.cpn;
            case "KRD_3YR":
            case "kRD_3YR":
                return this.krd3YR;
            case "KRD_5YR":
            case "kRD_5YR":
                return this.krd5YR;
            case "KRD_1YR":
            case "kRD_1YR":
                return this.krd1YR;
            case "ZV_SPREAD":
            case "zV_SPREAD":
                return this.zvSpread;
            case "ID":
            case "iD":
                return this.id;
        }
        return null;
    }

    void setValue(String? propertyName, Object? value) {
        switch (propertyName) {
            case "Category":
            case "category":
                this.category = value as String?;
                break;
            case "Type":
            case "type":
                this.type = value as String?;
                break;
            case "Spread":
            case "spread":
                this.spread = (value as num).toDouble();
                break;
            case "Open":
            case "open":
                this.open = (value as num).toDouble();
                break;
            case "Price":
            case "price":
                this.price = (value as num).toDouble();
                break;
            case "Buy":
            case "buy":
                this.buy = (value as num).toDouble();
                break;
            case "Sell":
            case "sell":
                this.sell = (value as num).toDouble();
                break;
            case "Change":
            case "change":
                this.change = (value as num).toDouble();
                break;
            case "ChangePercent":
            case "changePercent":
                this.changePercent = (value as num).toDouble();
                break;
            case "Volume":
            case "volume":
                this.volume = (value as num).toDouble();
                break;
            case "High":
            case "high":
                this.high = (value as num).toDouble();
                break;
            case "Low":
            case "low":
                this.low = (value as num).toDouble();
                break;
            case "YearlyHigh":
            case "yearlyHigh":
                this.yearlyHigh = (value as num).toDouble();
                break;
            case "YearlyLow":
            case "yearlyLow":
                this.yearlyLow = (value as num).toDouble();
                break;
            case "YearlyStart":
            case "yearlyStart":
                this.yearlyStart = (value as num).toDouble();
                break;
            case "YearlyChange":
            case "yearlyChange":
                this.yearlyChange = (value as num).toDouble();
                break;
            case "Settlement":
            case "settlement":
                this.settlement = value as String?;
                break;
            case "Contract":
            case "contract":
                this.contract = value as String?;
                break;
            case "Region":
            case "region":
                this.region = value as String?;
                break;
            case "Country":
            case "country":
                this.country = value as String?;
                break;
            case "Risk":
            case "risk":
                this.risk = value as String?;
                break;
            case "Sector":
            case "sector":
                this.sector = value as String?;
                break;
            case "Currency":
            case "currency":
                this.currency = value as String?;
                break;
            case "Security":
            case "security":
                this.security = value as String?;
                break;
            case "Issuer":
            case "issuer":
                this.issuer = value as String?;
                break;
            case "Maturity":
            case "maturity":
                this.maturity = value as String?;
                break;
            case "IndGroup":
            case "indGroup":
                this.indGroup = value as String?;
                break;
            case "IndSector":
            case "indSector":
                this.indSector = value as String?;
                break;
            case "IndCategory":
            case "indCategory":
                this.indCategory = value as String?;
                break;
            case "CpnTyp":
            case "cpnTyp":
                this.cpnTyp = value as String?;
                break;
            case "Cpn":
            case "cpn":
                this.cpn = value as String?;
                break;
            case "KRD_3YR":
            case "kRD_3YR":
                this.krd3YR = (value as num).toDouble();
                break;
            case "KRD_5YR":
            case "kRD_5YR":
                this.krd5YR = (value as num).toDouble();
                break;
            case "KRD_1YR":
            case "kRD_1YR":
                this.krd1YR = (value as num).toDouble();
                break;
            case "ZV_SPREAD":
            case "zV_SPREAD":
                this.zvSpread = (value as num).toDouble();
                break;
            case "ID":
            case "iD":
                this.id = (value as num).toDouble();
                break;
        }
    }
}

class FinancialDataService extends ListBase<FinancialDataDetails?> {
    final List<FinancialDataDetails?> _items = <FinancialDataDetails?>[];

    @override
    int get length => _items.length;

    @override
    set length(int value) => _items.length = value;

    @override
    FinancialDataDetails? operator [](int index) => _items[index];

    @override
    void operator []=(int index, FinancialDataDetails? value) => _items[index] = value;

    @override
    void add(FinancialDataDetails? element) => _items.add(element);

    // HttpClient out of dart:io rather than a package: the emitted library
    // depends on the product packages and intl, and nothing else, and the
    // Flutter host this serves is a desktop app.
    static Future<FinancialDataService> fetch() async {
        var url = "https://static.infragistics.com/xplatform/data/stocks/FinancialData1000.json";
        var client = HttpClient();
        try {
            var request = await client.getUrl(Uri.parse(url));
            var response = await request.close();
            if (response.statusCode != HttpStatus.ok) {
                throw HttpException('Financial data request failed: ${response.statusCode}', uri: Uri.parse(url));
            }
            var str = await response.transform(utf8.decoder).join();
            var json = jsonDecode(str) as List<dynamic>;
            return convertData(json);
        } finally {
            client.close();
        }
    }

    static FinancialDataService convertData(List<dynamic> arr) {
        var ret = FinancialDataService();
        for (var entry in arr) {
            var json = entry as Map<String, dynamic>;
            var item = FinancialDataDetails();
            item.category = _str(json, "Category");
            item.type = _str(json, "Type");
            item.contract = _str(json, "Contract");
            item.settlement = _str(json, "Settlement");
            item.region = _str(json, "Region");
            item.country = _str(json, "Country");
            item.risk = _str(json, "Risk");
            item.sector = _str(json, "Sector");
            item.issuer = _str(json, "Issuer");
            item.maturity = _str(json, "Maturity");
            item.indGroup = _str(json, "IndGroup");
            item.indSector = _str(json, "IndSector");
            item.indCategory = _str(json, "IndCategory");
            item.cpnTyp = _str(json, "CpnTyp");
            item.cpn = _str(json, "Cpn");
            item.spread = _num(json, "Spread");
            item.open = _num(json, "Open");
            item.price = _num(json, "Price");
            item.buy = _num(json, "Buy");
            item.sell = _num(json, "Sell");
            item.change = _num(json, "Change");
            item.changePercent = _num(json, "ChangePercent");
            item.high = _num(json, "High");
            item.low = _num(json, "Low");
            item.yearlyHigh = _num(json, "YearlyHigh");
            item.yearlyLow = _num(json, "YearlyLow");
            item.yearlyStart = _num(json, "YearlyStart");
            item.yearlyChange = _num(json, "YearlyChange");
            item.zvSpread = _num(json, "ZV_SPREAD");
            item.krd3YR = _num(json, "KRD_3YR");
            item.krd5YR = _num(json, "KRD_5YR");
            item.krd1YR = _num(json, "KRD_1YR");
            item.id = _num(json, "ID");
            ret.add(item);
        }
        return ret;
    }

    // Value<T> hands back the type's default when a key is absent, so these do
    // the same rather than throwing on a row that is missing one.
    static String? _str(Map<String, dynamic> json, String key) {
        var v = json[key];
        return v == null ? null : v.toString();
    }

    static double _num(Map<String, dynamic> json, String key) {
        var v = json[key];
        if (v is num) {
            return v.toDouble();
        }
        if (v is String) {
            return double.tryParse(v) ?? 0;
        }
        return 0;
    }
}
//end async data
