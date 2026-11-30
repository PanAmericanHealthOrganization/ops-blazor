using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.Clases
{

    public class Algoritmo
    {
        public List<Id> Ids { get; set; }
    }

    public class Id
    {
        public List<Statement> statements { get; set; }
        public Title title { get; set; }
        public Titleshort titleShort { get; set; }
        public Graphics graphics { get; set; }

    }
    public class Graphics
    {
        public string diagramAll { get; set; }
    }

    public class Title
    {
        public string titleEnglish { get; set; }
        public string titlePortuguese { get; set; }
        public string titleSpanish { get; set; }
    }

    public class Titleshort
    {
        public string titleShortEnglish { get; set; }
        public string titleShortPortuguese { get; set; }
        public string titleShortSpanish { get; set; }
    }

    public class Statement
    {
        public int orden { get; set; }
        public object noTakesTo { get; set; }
        public object yesTakesTo { get; set; }
        public object dontTakesTo { get; set; }
        public Statementtext statementText { get; set; }
        public Appendixa appendixA { get; set; }

        public List<Table> tables { get; set; }

        #region "Reference A - Z "
        public Referencea referenceA { get; set; }
        public Referenceb referenceB { get; set; }
        public Referencec referenceC { get; set; }
        public Referenced referenceD { get; set; }
        public Referencee referenceE { get; set; }
        public Referencef referenceF { get; set; }
        public Referenceg referenceG { get; set; }
        public Referenceh referenceH { get; set; }
        public Referencei referenceI { get; set; }
        public Referencej referenceJ { get; set; }
        public Referencek referenceK { get; set; }
        public Referencel referenceL { get; set; }
        public Referencem referenceM { get; set; }
        public Referencen referenceN { get; set; }
        public Referenceo referenceO { get; set; }
        public Referencep referenceP { get; set; }
        public Referenceq referenceQ { get; set; }
        public Referencer referenceR { get; set; }
        public References referenceS { get; set; }
        public Referencet referenceT { get; set; }
        public Referenceu referenceU { get; set; }
        public Referencev referenceV { get; set; }
        public Referencew referenceW { get; set; }
        public Referencex referenceX { get; set; }
        public Referencey referenceY { get; set; }
        public Referencez referenceZ { get; set; }
        #endregion
    }



    public class Statementtext
    {
        public string statementTextEnglish { get; set; }
        public string statementTextPortuguese { get; set; }
        public string statementTextSpanish { get; set; }
    }

    public class Appendixa
    {
        public string appendixATextEnglish { get; set; }
        public string appendixATextPortuguese { get; set; }
        public string appendixATextSpanish { get; set; }
    }


    #region "Referencias A - Z"

    public class Referencea
    {
        public string referenceAtextEnglish { get; set; }
        public string referenceAtextPortuguese { get; set; }
        public string referenceAtextSpanish { get; set; }
    }

    public class Referenceb
    {
        public string referenceBtextEnglish { get; set; }
        public string referenceBtextPortuguese { get; set; }
        public string referenceBtextSpanish { get; set; }
    }

    public class Referencec
    {
        public string referenceCtextEnglish { get; set; }
        public string referenceCtextPortuguese { get; set; }
        public string referenceCtextSpanish { get; set; }
    }


    public class Referenced
    {
        public string referenceDtextEnglish { get; set; }
        public string referenceDtextPortuguese { get; set; }
        public string referenceDtextSpanish { get; set; }
    }


    public class Referencee
    {
        public string referenceEtextEnglish { get; set; }
        public string referenceEtextPortuguese { get; set; }
        public string referenceEtextSpanish { get; set; }
    }


    public class Referencef
    {
        public string referenceFtextEnglish { get; set; }
        public string referenceFtextPortuguese { get; set; }
        public string referenceFtextSpanish { get; set; }
    }


    public class Referenceg
    {
        public string referenceGtextEnglish { get; set; }
        public string referenceGtextPortuguese { get; set; }
        public string referenceGtextSpanish { get; set; }
    }


    public class Referenceh
    {
        public string referenceHtextEnglish { get; set; }
        public string referenceHtextPortuguese { get; set; }
        public string referenceHtextSpanish { get; set; }
    }


    public class Referencei
    {
        public string referenceItextEnglish { get; set; }
        public string referenceItextPortuguese { get; set; }
        public string referenceItextSpanish { get; set; }
    }


    public class Referencej
    {
        public string referenceJtextEnglish { get; set; }
        public string referenceJtextPortuguese { get; set; }
        public string referenceJtextSpanish { get; set; }
    }


    public class Referencek
    {
        public string referenceKtextEnglish { get; set; }
        public string referenceKtextPortuguese { get; set; }
        public string referenceKtextSpanish { get; set; }
    }


    public class Referencel
    {
        public string referenceLtextEnglish { get; set; }
        public string referenceLtextPortuguese { get; set; }
        public string referenceLtextSpanish { get; set; }
    }


    public class Referencem
    {
        public string referenceMtextEnglish { get; set; }
        public string referenceMtextPortuguese { get; set; }
        public string referenceMtextSpanish { get; set; }
    }


    public class Referencen
    {
        public string referenceNtextEnglish { get; set; }
        public string referenceNtextPortuguese { get; set; }
        public string referenceNtextSpanish { get; set; }
    }


    public class Referenceo
    {
        public string referenceOtextEnglish { get; set; }
        public string referenceOtextPortuguese { get; set; }
        public string referenceOtextSpanish { get; set; }
    }


    public class Referencep
    {
        public string referencePtextEnglish { get; set; }
        public string referencePtextPortuguese { get; set; }
        public string referencePtextSpanish { get; set; }
    }


    public class Referenceq
    {
        public string referenceQtextEnglish { get; set; }
        public string referenceQtextPortuguese { get; set; }
        public string referenceQtextSpanish { get; set; }
    }


    public class Referencer
    {
        public string referenceRtextEnglish { get; set; }
        public string referenceRtextPortuguese { get; set; }
        public string referenceRtextSpanish { get; set; }
    }


    public class References
    {
        public string referenceStextEnglish { get; set; }
        public string referenceStextPortuguese { get; set; }
        public string referenceStextSpanish { get; set; }
    }


    public class Referencet
    {
        public string referenceTtextEnglish { get; set; }
        public string referenceTtextPortuguese { get; set; }
        public string referenceTtextSpanish { get; set; }
    }


    public class Referenceu
    {
        public string referenceUtextEnglish { get; set; }
        public string referenceUtextPortuguese { get; set; }
        public string referenceUtextSpanish { get; set; }
    }


    public class Referencev
    {
        public string referenceVtextEnglish { get; set; }
        public string referenceVtextPortuguese { get; set; }
        public string referenceVtextSpanish { get; set; }
    }


    public class Referencew
    {
        public string referenceWtextEnglish { get; set; }
        public string referenceWtextPortuguese { get; set; }
        public string referenceWtextSpanish { get; set; }
    }


    public class Referencex
    {
        public string referenceXtextEnglish { get; set; }
        public string referenceXtextPortuguese { get; set; }
        public string referenceXtextSpanish { get; set; }
    }


    public class Referencey
    {
        public string referenceYtextEnglish { get; set; }
        public string referenceYtextPortuguese { get; set; }
        public string referenceYtextSpanish { get; set; }
    }


    public class Referencez
    {
        public string referenceZtextEnglish { get; set; }
        public string referenceZtextPortuguese { get; set; }
        public string referenceZtextSpanish { get; set; }
    }

    #endregion
    public class Row
    {
        public string descriptionEnglish { get; set; }
        public string descriptionSpanish { get; set; }
        public string descriptionPortuguese { get; set; }
        public string titleEnglish { get; set; }
        public string titleSpanish { get; set; }
        public string titlePortuguese { get; set; }
        public string clase { get; set; }
    }

    public class Table
    {
        public List<Row> rows { get; set; }
        public string tablaTextSpanish { get; set; }
        public string tablaTextEnglish { get; set; }
        public string tablaTextPortuguese { get; set; }
    }


}
