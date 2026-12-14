using FindIFBot.Configuration;
using Microsoft.Extensions.Options;

namespace FindIFBot.Handlers
{
    public class AskHandler : ICommandHandler
    {
        private readonly SubmissionOptions _limits;

        public AskHandler(IOptions<SubmissionOptions> limits)
        {
            _limits = limits.Value;
        }

        public string Handle() =>
            "👋 <b>Напишіть запит одним повідомленням</b> — так його швидше опрацюють.\n\n" +

            "✍️ <b>Вкажіть:</b> суть прохання, район / бюджет / дедлайн (якщо є) " +
            "та контакт (@username або телефон за потреби).\n\n" +

            "📌 <b>Приклад:</b> «Вітаю! Потрібен сантехнік у Крихівцях. Писати @username або відповідь залиште у коментарях»\n\n" +

            $"🖼️ До {_limits.MaxAlbumPhotoCount} фото альбомом " +
            "(для оренди / продажу / загубленого — 2–5). Без відео й гіфок.";
    }
}