using QL_Notificacao;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Support.Validation
{
    public class ValidationRadioButtonList : ValidationField
    {
        public RadioButtonList field;

        public ValidationRadioButtonList(RadioButtonList field, string errorMessage) : base(field)
        {
            this.field = field;
            this.errorMessage = errorMessage;
        }

        public override void Clear()
        {
            field.SelectedIndex = -1;
        }

        public override void Focus()
        {
            field.Focus();
        }

        public override bool IsValid(Page page)
        {
            if (field.SelectedIndex == -1)
            {
                UtilClasse.Mensagem(page, errorMessage, null);

                return false;
            }
            else
            {
                return true;
            }
        }
    }
}