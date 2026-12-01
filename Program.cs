namespace Assignment5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 1 - Question 1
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
        }
    }
}
