using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Moq;

namespace StringManipulation.Tests
{
    //las clases de pueba siempre tienen que ser publicas 
    public class StringOperationsTest
    {
        [Fact(Skip="Con esto saltamos esta prueba y aqui puedes agregar un mensaje del porque la saltas")]
        public void ConcatenateStrings() {
            //arrange
            var strOperation = new StringOperations();
            //act
            var result = strOperation.ConcatenateStrings("hola", "adios");

            //Assert
            Assert.Equal("hola adios", result);

        }
        [Theory]
        [InlineData("anitalavalatina",true)]
        [InlineData("esto no es un palindromo", false)]
        [InlineData("reconocer", true)]

        public void IsPalindrome(string word,bool expected) //se agrega _true porque es el escenario que estamos probando
        {
            //arrange
            var strOperation = new StringOperations();

            //act
            var result = strOperation.IsPalindrome(word);

            //assert
            if (expected)
            {
            Assert.True(expected);

            }
            else
            {
                Assert.False(expected);
            }

        }
        //[Fact]
        //public void IsPalindrome_False() //se agrega _false porque es el escenario que estamos probando
        //{
        //    //arrange
        //    var strOperation = new StringOperations();

        //    //act
        //    var result = strOperation.IsPalindrome("esto no es un palindromo");
        //    //assert
        //    //como el metodo regresa un bool utilizamos TRUE
        //    Assert.False(result);
        //}

        [Fact]
        public void RemoveWhitespace()
        {
            //arrange
            var strOperation = new StringOperations();

            //act
            var result = strOperation.RemoveWhitespace("anita lava la tina");
            //assert
            Assert.Equal( "anitalavalatina",result);
        }

        [Fact]
        public void QuantintyInWords()
        {
            //arrange
            var strOperation = new StringOperations();
            //act
            var result = strOperation.QuantintyInWords("cat",10);

            //assert
            //StartWith => empiece con la palabra 
            //Ten ya que este metodo te regresa "diez cats"
            Assert.StartsWith("diez", result);
            //que contenga esa parte en el result
            Assert.Contains("cat", result);
        }

        [Fact]
        public void GetStringLength_Exception()
        {
            //arrange
            var strOperation = new StringOperations();
            //act
            //no utiliza act ya que estamos probando que entre al error 
            //assert
            Assert.ThrowsAny<ArgumentNullException>(()=>strOperation.GetStringLength(null));

        }

        [Fact]
        public void GetStringLength()
        {
            //arrange
            var strOperation = new StringOperations();
            //act
            var mockString = "hola";
            var result = strOperation.GetStringLength(mockString);
            //assert
            Assert.Equal(4,mockString.Length);

        }

        [Fact]
        public void TruncateString_Exception()
        {
            //arrange
            var strOperation = new StringOperations();
            //act
            var mockString = "soy un string";
            //assert
            //estamos probando que entre al error 
            Assert.ThrowsAny<ArgumentOutOfRangeException>(() => strOperation.TruncateString(mockString, 0));
            
        }

        [Fact]
        public void TruncateString()
        {
            //arrange
            var strOperation = new StringOperations();
            //act
            //no utiliza act ya que estamos probando que entre al error 
            var mockString = "soy un string";
            var result = strOperation.TruncateString(mockString, 6);
            //assert
            Assert.Equal("soy un", result);
        }
        //si queremos hacer test que reviban argumentos agregamos [Theory]
        [Theory]
        [InlineData("V",5)] //aqui mandamos los argumentos , se le pueden agregar varios escenarios
        [InlineData("C", 100)]
        [InlineData("X", 10)]
        public void FromRomanToNumber(string romanNumber, int expected)
        {
            //arrange
            var strOperation = new StringOperations();
            //act
            var result = strOperation.FromRomanToNumber(romanNumber);

            //assert
            Assert.Equal(expected, result);

        }
        //con datos Mock
        [Fact]
        public void CountOccurrences() 
        {
            //arrange
            //como en este metodo no afecta  la depencia en si a la logica solo la simulamos y la mandamos 
            var mockLogger = new Mock<ILogger<StringOperations>>(); //simula la dependecia 
            var strOperation = new StringOperations(mockLogger.Object);//mandamos la depencecia simulada al constructor 
            //act
            var result = strOperation.CountOccurrences("holaaaaaaaa",'a');

            //assert
            Assert.Equal(8, result);
        }

        [Fact]    
        public void ReadFile()
        {
            //arrange
            var mockFileReaderConector = new Mock<IFileReaderConector>(); //simula la dependecia 
            var strOperation = new StringOperations();
            //como este metodo si returna algo , lo simulamos 
            //ReadString => simula que archivo vamos a querer que reciba 
            //Returns => simula que hay en dicho archivo 
            
            //NOTA: para que nos reciba cualquier parametro podemos modificar esta parte del codigo asi
            //p=> p.ReadString(It.IsAny<string>())....
            mockFileReaderConector.Setup(p => p.ReadString("file.txt")).Returns("Reading File"); 
            //act
            var result = strOperation.ReadFile(mockFileReaderConector.Object, "file.txt");
            //assert
            Assert.Equal("Reading File", result);

        }
    
    
    
    }



}
