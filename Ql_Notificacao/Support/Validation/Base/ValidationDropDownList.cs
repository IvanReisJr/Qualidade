using QL_Notificacao;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Support.Validation
{
    public class ValidationDropDownList : ValidationField
    {
        public DropDownList field;

        public ValidationDropDownList(DropDownList field, string errorMessage) : base(field)
        {
            this.field = field;
            this.errorMessage = errorMessage;
        }

        public override void Clear()
        {
            field.SelectedValue = "-1";
        }

        public override void Focus()
        {
            field.Focus();
        }

        public override bool IsValid(Page page)
        {
            if (field.SelectedValue == "-1")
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