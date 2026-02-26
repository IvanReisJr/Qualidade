using System.Web.UI;
using System.Web.UI.WebControls;

namespace Support.Validation
{
    public abstract class ValidationField
    {
        protected WebControl control;

        protected string errorMessage;
        public ValidationField(WebControl control)
        {
            this.control = control;
        }

        public abstract bool IsValid(Page page);

        public abstract void Focus();

        public abstract void Clear();

        public virtual void Enable(bool value)
        {
            control.Enabled = value;
        }
    }
}