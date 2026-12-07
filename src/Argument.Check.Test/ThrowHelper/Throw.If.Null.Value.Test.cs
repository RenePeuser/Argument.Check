#pragma warning disable 649

namespace Argument.Check.Test.ThrowHelper
{
    [TestClass]
    public class IfNullValueTest
    {
        private readonly Guid? _nullGuid;
        private readonly Guid _notNullGuid = Guid.Parse("5e4a1c2b-0000-4000-8000-000000000001");
        private readonly int? _nullInt;

        [TestMethod]
        public void Should_Throw_An_Exception_If_Nullable_Value_Type_Has_No_Value()
        {
            _ = Assert.ThrowsExactly<ArgumentNullException>(() => TestMethod(_nullGuid));
        }

        [TestMethod]
        public void Should_Throw_An_Exception_With_Correct_Exception_Message_If_Nullable_Value_Type_Has_No_Value()
        {
            var exception = Assert.ThrowsExactly<ArgumentNullException>(() => TestMethod(_nullGuid));

            Assert.AreEqual("Value cannot be null. (Parameter 'argument')", exception.Message);
        }

        [TestMethod]
        public void Should_Use_The_Argument_Expression_As_Parameter_Name()
        {
            var exception = Assert.ThrowsExactly<ArgumentNullException>(() => TestCapabilityId(_nullGuid));

            Assert.AreEqual("capabilityId", exception.ParamName);
        }

        [TestMethod]
        public void Should_Return_The_Value_If_Nullable_Value_Type_Has_A_Value()
        {
            Assert.AreEqual(_notNullGuid, Throw.IfNull<Guid>(_notNullGuid));
        }

        [TestMethod]
        public void Should_Return_Default_Value_Of_Value_Type_If_It_Has_A_Value()
        {
            Assert.AreEqual(0, Throw.IfNull<int>(0));
        }

        [TestMethod]
        public void Should_Return_The_Value_Of_Nullable_Int_If_It_Has_A_Value()
        {
            Assert.AreEqual(42, Throw.IfNull<int>(42));
        }

        [TestMethod]
        public void Should_Throw_An_Exception_If_Nullable_Int_Has_No_Value()
        {
            _ = Assert.ThrowsExactly<ArgumentNullException>(() => Throw.IfNull(_nullInt));
        }

        [TestMethod]
        public void Should_Keep_Using_The_Reference_Overload_For_Reference_Types()
        {
            var exception = Assert.ThrowsExactly<ArgumentNullException>(() => TestReference(null));

            Assert.AreEqual("Value cannot be null. (Parameter 'argument')", exception.Message);
        }

        private static void TestMethod(Guid? argument)
        {
            _ = Throw.IfNull(argument);
        }

        private static void TestCapabilityId(Guid? capabilityId)
        {
            _ = Throw.IfNull(capabilityId);
        }

        private static void TestReference(string? argument)
        {
            _ = Throw.IfNull(argument);
        }
    }
}
