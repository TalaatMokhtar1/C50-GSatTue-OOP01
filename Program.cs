namespace Assignment5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region  Question 1
            // a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            // b) What happens when a Customer variable is copied into another variable and one variable modifies the object?

            // a) DeliveryAddress ده struct يعني Value Type.
            // لما ننسخه في متغير تاني (a2 = a1)، C# بتنسخ البيانات نفسها
            // في المتغير الجديد (Copy by Value).
            // فلما نعدّل على النسخة (a2)، التعديل بيحصل فيها بس،
            // والمتغير الأصلي (a1) مبيتأثرش وبيفضل زي ما هو.


            // b) Customer ده class يعني Reference Type.
            // لما ننسخه في متغير تاني (c2 = c1)، اللي بيتنسخ هو الـ Reference
            // مش نسخة جديدة من الـ object نفسه.
            // فالاتنين بيشاوروا على نفس الـ object، وأي تعديل على بياناته

            #endregion

            #region  Question 2

            // a) Identify at least three problems with this design from an encapsulation perspective.
            // b) How can private fields and public properties improve this design

            // a) مشاكل ال Encapsulation:
            // 1- مفيش Validation: ممكن نحط قيم غلط زي Weight = -5 أو Description فاضية.
            // 2- مفيش Access Control: أي حد يقدر يقرأ ويعدّل الـ public fields مباشرة.
            // 3- مفيش Data Hiding: البيانات الداخلية مكشوفة، وده بيصعّب التعديل مستقبلاً.

            // b) تحسين التصميم باستخدام private fields و public properties:
            // 1- Validation: نتحقق من القيم في set قبل تخزينها ونرفض القيم الغلط.
            // 2- Access Control: نتحكم في القراءة والتعديل باستخدام get و set، زي get بس أو private set.
            // 3- Data Hiding: نقدر نضيف شروط أو نحسب قيم زي EstimatedCost من غير ما نأثر على الكود الخارجي.


            #endregion
        }
    }
}
