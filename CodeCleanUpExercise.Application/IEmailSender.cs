namespace OrderProcessor.CodeCleanUpExercise.Application;

public interface IEmailSender
{
    Task SendEmail(string who, string body);
}