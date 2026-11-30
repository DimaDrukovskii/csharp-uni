namespace FoodDiary.DataAccess;

// Ошибка хранилища. DataAccess бросает, сервис ловит и превращает в сообщение для экрана.
public sealed class StorageException : Exception
{
    public StorageException(string message) : base(message)
    {
    }

    public StorageException(string message, Exception inner) : base(message, inner)
    {
    }
}
