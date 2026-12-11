using EtkinlikBiletOtomasyonu.Entities;

namespace EtkinlikBiletOtomasyonu.DataAccess;

public static class UserSession
{
    public static User? CurrentUser { get; set; }
}
