//参考: https://qiita.com/iceblue/items/4026944190f566c58c0c
using Spire.Pdf;
using Spire.Pdf.Utilities;
using System.Text;

// PdfDocumentクラスのインスタンスを作成
var pdf = new PdfDocument();

// PDFドキュメントを読み込む
pdf.LoadFromFile(@"C:\Users\proje\Downloads\Kanazawa-Univ-and-Higashikanazawa_20260315.pdf");

// PdfTableExtractorクラスのインスタンスを作成
var tableExtractor = new PdfTableExtractor(pdf);

// PDFドキュメント内のページをループしてテーブルを抽出
for (var i = 0; i < pdf.Pages.Count; i++)
{
    // 現在のページからテーブルを抽出
    var tables = tableExtractor.ExtractTable(i);

    // テーブルリストがnullでない場合、テーブルをループ処理
    if (tables != null)
    {
        for (var j = 0; j < tables.Length; j++)
        {
            // 現在のテーブルを取得
            var table = tables[j];
            var tableData = "";

            // テーブル内の行と列をループ処理
            for (var k = 0; k < table.GetRowCount(); k++)
            {
                for (var l = 0; l < table.GetColumnCount(); l++)
                {
                    // 現在のセルからテキストを取得
                    var cellText = table.GetText(k, l);
                    var cleanText = cellText.Replace("\r\n", "").Replace("\n", "");

                    if (l < table.GetColumnCount() - 1)
                    {
                        tableData += cleanText + " ";
                    }
                    else
                    {
                        tableData += cleanText;
                    }
                }
                tableData += "\n";
            }

            // テーブルデータをテキストファイルに書き込む
            File.WriteAllText($"Page-{i + 1}-Table-{j + 1}.txt", tableData, Encoding.UTF8);
        }
    }
}
