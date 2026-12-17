using System.Collections.Generic;
using UnityEngine;

public interface Interface001
{

	Material get_spriteMaterial();

	void set_spriteMaterial(Material material18);

	List<UISpriteData> get_spriteList();

	void set_spriteList(List<UISpriteData> listOfUISpriteData1);

	Texture get_texture();

	float get_pixelSize();

	void set_pixelSize(float number1109);

	bool get_premultipliedAlpha();

	Interface001 get_replacement();

	void set_replacement(Interface001 interface001_2);

	UISpriteData Method00439(string text439);

	global::Class103<string> Method00440();

	global::Class103<string> Method00440(string text440);

	bool Method00441(Interface001 interface001_3);

	void Method00063();

	void Method00442();
}
