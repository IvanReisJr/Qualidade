using QL_Notificacao;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Support.Validation
{
    public class ValidationTextFieldLimit4000 : ValidationTextField
    {
        public string fieldName;

        public ValidationTextFieldLimit4000(TextBox field, string fieldName) : base(field)
        {
            this.field = field;
            this.fieldName = fieldName;
        }

        public override void Focus()
        {
            field.Focus();
        }

        public override bool IsValid(Page page)
        {
            if (field.Text.Trim().Length == 0)
            {
                const string MESSAGE_MIDDLE = " não pode estar em branco.";

                UtilClasse.Mensagem(page, (fieldName + MESSAGE_MIDDLE), null);

                return false;
            }
            else if (field.Text.Length >= 4000)
            {
                const string MESSAGE_MIDDLE = " passou do limite de 3999 caracteres permitidos para o campo.";

                UtilClasse.Mensagem(page, (fieldName + MESSAGE_MIDDLE), null);

                return false;
            }

            return IsFirstCharacterAllowed(page);
        }
    }
}