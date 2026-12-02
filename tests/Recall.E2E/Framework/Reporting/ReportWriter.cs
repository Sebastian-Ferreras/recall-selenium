using System.Globalization;
using System.Net;
using System.Text;
using Recall.E2E.Framework.Model;

namespace Recall.E2E.Framework.Reporting;

public static class ReportWriter
{
    private const string Css = """
        body { font-family: Segoe UI, Arial, sans-serif; margin: 0; padding: 24px; background: #f5f6f8; color: #1f2933; }
        h1 { margin: 0 0 4px; font-size: 24px; }
        .meta { color: #52606d; margin-bottom: 20px; }
        .cards { display: flex; gap: 12px; margin-bottom: 24px; flex-wrap: wrap; }
        .card { background: #fff; border-radius: 8px; padding: 12px 20px; min-width: 120px; box-shadow: 0 1px 3px rgba(0,0,0,.1); }
        .card .value { font-size: 28px; font-weight: 700; }
        .card .label { color: #52606d; font-size: 13px; }
        table { width: 100%; border-collapse: collapse; background: #fff; border-radius: 8px; overflow: hidden; box-shadow: 0 1px 3px rgba(0,0,0,.1); }
        th, td { text-align: left; padding: 8px 12px; border-bottom: 1px solid #e4e7eb; vertical-align: top; font-size: 14px; }
        th { background: #e4e7eb; }
        .badge { display: inline-block; padding: 2px 10px; border-radius: 999px; color: #fff; font-size: 12px; font-weight: 600; }
        .pass { background: #2f9e44; }
        .fail { background: #e03131; }
        pre { margin: 0; white-space: pre-wrap; word-break: break-word; font-size: 12px; }
        tr.failed td { background: #fff5f5; }
        .thumb { width: 160px; border: 1px solid #cbd2d9; border-radius: 4px; display: block; }
        footer { color: #52606d; font-size: 13px; margin-top: 8px; }
        .index { margin-bottom: 24px; display: flex; gap: 8px; flex-wrap: wrap; align-items: center; }
        .index a { padding: 2px 10px; border-radius: 999px; background: #fff; border: 1px solid #cbd2d9; color: #1f2933; text-decoration: none; font-size: 13px; }
        .index a.has-fail { border-color: #e03131; color: #e03131; }
        section { margin-bottom: 28px; }
        h2 { font-size: 18px; margin: 0 0 8px; }
        .subtotal { font-size: 14px; font-weight: 600; margin-left: 8px; color: #2f9e44; }
        .subtotal.has-fail { color: #e03131; }
        """;

    public static string Write(RunSummary summary, string runFolder)
    {
        Directory.CreateDirectory(runFolder);
        var path = Path.Combine(runFolder, "report.html");
        File.WriteAllText(path, Build(summary), new UTF8Encoding(false));
        return path;
    }

    private static string Build(RunSummary summary)
    {
        var date = summary.StartedAt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        var html = new StringBuilder();

        html.AppendLine("<!DOCTYPE html>");
        html.AppendLine("<html lang=\"es\">");
        html.AppendLine("<head>");
        html.AppendLine("<meta charset=\"utf-8\">");
        html.AppendLine("<meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">");
        html.AppendLine($"<title>Reporte E2E · Recall · {Encode(date)}</title>");
        html.AppendLine($"<style>{Css}</style>");
        html.AppendLine("</head>");
        html.AppendLine("<body>");

        html.AppendLine("<h1>Reporte de pruebas E2E · Recall</h1>");
        html.AppendLine($"<div class=\"meta\">Fecha: {Encode(date)} · Navegador: {summary.Browser} · URL: {Encode(summary.BaseUrl)} · Headless: {(summary.Headless ? "si" : "no")} · Duración total: {Seconds(summary.Duration)} s</div>");

        html.AppendLine("<div class=\"cards\">");
        AppendCard(html, summary.Total.ToString(CultureInfo.InvariantCulture), "Total");
        AppendCard(html, summary.PassedCount.ToString(CultureInfo.InvariantCulture), "Pasan");
        AppendCard(html, summary.FailedCount.ToString(CultureInfo.InvariantCulture), "Fallan");
        AppendCard(html, summary.PassRate.ToString("F0", CultureInfo.InvariantCulture) + "%", "Éxito");
        html.AppendLine("</div>");

        var stories = summary.Results.GroupBy(r => r.Case.Story).ToList();

        html.AppendLine("<nav class=\"index\">Historias:");
        foreach (var story in stories)
        {
            var hasFail = story.Any(r => !r.Passed);
            html.AppendLine($"<a href=\"#{Anchor(story.Key)}\"{(hasFail ? " class=\"has-fail\"" : "")}>{Encode(story.Key)}</a>");
        }
        html.AppendLine("</nav>");

        foreach (var story in stories)
        {
            AppendStory(html, story.Key, story.ToList());
        }

        var captures = summary.Results.Count(r => r.ScreenshotPath is not null);
        html.AppendLine($"<footer>Capturas: {captures} · Generado por Recall.E2E sin frameworks de pruebas</footer>");

        html.AppendLine("</body>");
        html.AppendLine("</html>");
        return html.ToString();
    }

    private static void AppendStory(StringBuilder html, string story, List<TestResult> results)
    {
        var passed = results.Count(r => r.Passed);
        var failClass = passed == results.Count ? "" : " has-fail";

        html.AppendLine($"<section id=\"{Anchor(story)}\">");
        html.AppendLine($"<h2>{Encode(story)}<span class=\"subtotal{failClass}\">{passed}/{results.Count} pasan</span></h2>");
        html.AppendLine("<table>");
        html.AppendLine("<thead><tr><th>ID</th><th>Tipo</th><th>Nombre</th><th>Duración (s)</th><th>Resultado</th><th>Error</th><th>Captura</th></tr></thead>");
        html.AppendLine("<tbody>");
        foreach (var result in results)
        {
            AppendRow(html, result);
        }
        html.AppendLine("</tbody>");
        html.AppendLine("</table>");
        html.AppendLine("</section>");
    }

    private static void AppendCard(StringBuilder html, string value, string label) =>
        html.AppendLine($"<div class=\"card\"><div class=\"value\">{Encode(value)}</div><div class=\"label\">{Encode(label)}</div></div>");

    private static void AppendRow(StringBuilder html, TestResult result)
    {
        var badge = result.Passed
            ? "<span class=\"badge pass\">Pasa</span>"
            : "<span class=\"badge fail\">Falla</span>";
        var error = string.IsNullOrEmpty(result.Error) ? "" : $"<pre>{Encode(result.Error)}</pre>";
        var screenshot = result.ScreenshotPath is null
            ? "Sin captura"
            : $"<a href=\"{Encode(result.ScreenshotPath)}\" target=\"_blank\"><img class=\"thumb\" loading=\"lazy\" src=\"{Encode(result.ScreenshotPath)}\" alt=\"Captura de {Encode(result.Case.Id)}\"></a>";

        html.AppendLine($"<tr{(result.Passed ? "" : " class=\"failed\"")}>"
            + $"<td>{Encode(result.Case.Id)}</td>"
            + $"<td>{Encode(result.Case.Type.Label())}</td>"
            + $"<td>{Encode(result.Case.Name)}</td>"
            + $"<td>{Seconds(result.Duration)}</td>"
            + $"<td>{badge}</td>"
            + $"<td>{error}</td>"
            + $"<td>{screenshot}</td>"
            + "</tr>");
    }

    private static string Anchor(string story) => Encode(story.ToLowerInvariant());

    private static string Seconds(TimeSpan duration) =>
        duration.TotalSeconds.ToString("F1", CultureInfo.InvariantCulture);

    private static string Encode(string? text) => WebUtility.HtmlEncode(text ?? "");
}
