using System.Text.Json;

namespace HospitalManagementUI.Helpers
{
    public static class ApiErrorHelper
    {
        public static async Task<string> GetErrorMessageAsync(
            HttpResponseMessage response,
            string fallbackMessage)
        {
            // Do not expose internal server errors
            if ((int)response.StatusCode >= 500)
            {
                return "A server error occurred. Please try again.";
            }

            var responseBody = await response.Content
                .ReadAsStringAsync();

            if (string.IsNullOrWhiteSpace(responseBody))
            {
                return fallbackMessage;
            }

            try
            {
                using var document =
                    JsonDocument.Parse(responseBody);

                var root = document.RootElement;

                if (root.ValueKind != JsonValueKind.Object)
                {
                    return fallbackMessage;
                }

                // 1. ValidationProblemDetails errors
                if (root.TryGetProperty(
                    "errors", out var errors) &&
                    errors.ValueKind == JsonValueKind.Object)
                {
                    var validationMessages =
                        new List<string>();

                    foreach (var error in errors.EnumerateObject())
                    {
                        if (error.Value.ValueKind ==
                            JsonValueKind.Array)
                        {
                            foreach (var item in
                                error.Value.EnumerateArray())
                            {
                                if (item.ValueKind ==
                                    JsonValueKind.String)
                                {
                                    var message = item.GetString();

                                    if (!string.IsNullOrWhiteSpace(
                                        message))
                                    {
                                        validationMessages.Add(
                                            message);
                                    }
                                }
                            }
                        }
                    }

                    if (validationMessages.Count > 0)
                    {
                        return string.Join(
                            " ",
                            validationMessages.Distinct());
                    }
                }

                // 2. ProblemDetails detail
                if (root.TryGetProperty(
                    "detail", out var detail) &&
                    detail.ValueKind == JsonValueKind.String)
                {
                    var message = detail.GetString();

                    if (!string.IsNullOrWhiteSpace(message))
                    {
                        return message;
                    }
                }

                // 3. Custom error message
                if (root.TryGetProperty(
                    "message", out var customMessage) &&
                    customMessage.ValueKind ==
                    JsonValueKind.String)
                {
                    var message = customMessage.GetString();

                    if (!string.IsNullOrWhiteSpace(message))
                    {
                        return message;
                    }
                }

                // 4. ProblemDetails title
                if (root.TryGetProperty(
                    "title", out var title) &&
                    title.ValueKind == JsonValueKind.String)
                {
                    var message = title.GetString();

                    if (!string.IsNullOrWhiteSpace(message))
                    {
                        return message;
                    }
                }
            }
            catch (JsonException)
            {
                return fallbackMessage;
            }

            return fallbackMessage;
        }
    }
}