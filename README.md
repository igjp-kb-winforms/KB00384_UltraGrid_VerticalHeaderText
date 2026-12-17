# UltraGrid ヘッダ文字を縦表示する方法

UltraGrid の列ヘッダの文字を、縦書きで表示するサンプルです。
列ヘッダの `Header.TextOrientation` に `TextOrientationInfo.Vertical` を指定しています。

詳しい解説は、KB 記事「[UltraGrid ヘッダ文字を縦表示する方法](https://kb.jp.infragistics.com/?p=384)」を参照してください。

## ポイント

- [Form1.cs](UltraGrid_VerticalHeaderText_CS/Form1.cs): 1 番目の列の `Header.TextOrientation` に `Infragistics.Win.TextOrientationInfo.Vertical` を指定しています。

## 実行方法

Visual Studio でソリューション `UltraGrid_VerticalHeaderText_CS.sln` を開いて実行してください。
ターゲットフレームワークは .NET Framework 4.7.2 です。
Infragistics Windows Forms v19.1 のアセンブリ (`Infragistics4.*.v19.1`) への参照が必要です。サンプルには含まれていないため、該当する版の製品をインストールするか、参照を設定し直してください。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
