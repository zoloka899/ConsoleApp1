using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using HonapokApp;

namespace EvszakKiszamolasTest_
{
   

    namespace HonapokTests
    {
        [TestClass]
        public class EvszakTests
        {
            [TestMethod]
            public void TavaszTeszt()
            {
                Assert.AreEqual("tavasz", EvszakKiszamolo.Evszak(4));
            }

            [TestMethod]
            public void NyarTeszt()
            {
                Assert.AreEqual("nyár", EvszakKiszamolo.Evszak(7));
            }

            [TestMethod]
            public void OszTeszt()
            {
                Assert.AreEqual("ősz", EvszakKiszamolo.Evszak(10));
            }

            [TestMethod]
            public void TelTeszt()
            {
                Assert.AreEqual("tél", EvszakKiszamolo.Evszak(1));
            }

            [TestMethod]
            [ExpectedException(typeof(System.ArgumentOutOfRangeException))]
            public void HibasHonapTeszt()
            {
                EvszakKiszamolo.Evszak(13);
            }
        }
    }

}
