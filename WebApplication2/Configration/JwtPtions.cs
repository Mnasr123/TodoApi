namespace WebApplication2.Configration
{
    public class JwtPtions
    {


        public string Issuer { get; set; }
        public string Audience { get; set; }
        public int Lifetime { get; set; }
            public string SigningKey { get; set; } 

    }


}
