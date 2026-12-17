using System.Collections.Generic;
using UnityEngine;

public interface Interface011
{

	BMFont get_bmFont();

	void set_bmFont(BMFont bMFont1);

	int get_texWidth();

	void set_texWidth(int number1987);

	int get_texHeight();

	void set_texHeight(int number1988);

	bool get_hasSymbols();

	List<BMSymbol> get_symbols();

	void set_symbols(List<BMSymbol> listOfBMSymbol1);

	Interface001 get_atlas();

	void set_atlas(Interface001 interface001_10);

	UISpriteData Method00439(string text1019);

	Material get_material();

	void set_material(Material material26);

	bool get_premultipliedAlphaShader();

	bool get_packedFontShader();

	Texture2D get_texture();

	Rect get_uvRect();

	void set_uvRect(Rect rect25);

	string get_spriteName();

	void set_spriteName(string text1020);

	bool get_isValid();

	int get_defaultSize();

	void set_defaultSize(int number1989);

	UISpriteData get_sprite();

	Interface011 get_replacement();

	void set_replacement(Interface011 interface011_4);

	bool get_isDynamic();

	Font get_dynamicFont();

	void set_dynamicFont(Font font4);

	FontStyle get_dynamicFontStyle();

	void set_dynamicFontStyle(FontStyle fontStyle3);

	bool Method00441(Interface011 interface011_5);

	void Method00063();

	void Method04118();

	BMSymbol Method04119(string text1021, int number1991, int number1990);

	void Method04120(string text1023, string text1022);

	void Method04121(string text1024);

	void Method04122(string text1026, string text1025);

	bool Method04123(string text1027);
}
