using QL_Notificacao;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Support.Validation
{
    public class ValidationTextField : ValidationField
    {
        public TextBox field;

        public ValidationTextField(TextBox field, string errorMessage="Campo Obrigatório") : base(field)
        {
            this.field = field;

            base.errorMessage = errorMessage;
        }

        public override void Clear()
        {
            field.Text = string.Empty;
        }

        public override void Focus()
        {
            field.Focus();
        }

        public override bool IsValid(Page page)
        {
            //Check if empty
            if (field.Text.Trim().Length == 0)
            {
                UtilClasse.Mensagem(page, errorMessage, null);

                return false;
            }

            //return true;
            return IsFirstCharacterAllowed(page);
        }

        public bool IsFirstCharacterAllowed(Page page)
        {
            if(!IsFirstCharacterAllowed(field))
            {
                UtilClasse.Mensagem(page, "Favor iniciar a resposta com letras ou números.", null);

                return false;
            }

            return true;
        }

        public static bool IsFirstCharacterAllowed(TextBox field)
        {
            int firstCharCode = field.Text[0];

            if (48 <= firstCharCode && firstCharCode <= 57 ) { return true; } //From 0~9
            if (65 <= firstCharCode && firstCharCode <= 90 ) { return true; } //From A~Z
            if (97 <= firstCharCode && firstCharCode <= 122) { return true; } //From a~z

            if (firstCharCode >= 127) { return true; } //ASCII EXTENDED CHARACTERS

            return false;
        }
    }
}