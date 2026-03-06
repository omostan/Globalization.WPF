namespace Globalization.WPF.ViewModel;

public class BaseModel 
{
    public static BaseModel Instance
    {
        get
        {
            field ??= new BaseModel();
            return field;
        }
    }

    public ImportModule ImportCatalog
    {
        get
        {
            field ??= new ImportModule();
            return field;
        }
    }

		
}