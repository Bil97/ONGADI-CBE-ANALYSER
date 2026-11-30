using ONGADI_CBE_ANALYSER.Shared.Services;

namespace ONGADI_CBE_ANALYSER.Web.Services
{
    public class FormFactor : IFormFactor
    {
        public string GetFormFactor()
        {
            return "Web";
        }

        public string GetPlatform()
        {
            return Environment.OSVersion.ToString();
        }
    }
}
