namespace LibraryCatalog.Services;

//klasa ServiceResut perdoret per te kthyer rezultat ne baze te veprimeve
//jo me status HTTP
public class ServiceResult<T>
{
    public bool Success { get; private set; }
    public string? ErrorMessage { get; private set; }
    public T? Data { get; private set; }

    //kthejme OK nqs rezultati eshte i sakte
    public static ServiceResult<T> Ok(T data)
        => new() { Success = true, Data = data };
    
    //kthejme Fail nqs ka gabime ne veprime
    public static ServiceResult<T> Fail(string errorMessage)
    => new() {Success = false , ErrorMessage = errorMessage};

}