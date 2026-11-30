class Algoritmo {
    constructor() {
        this.ids = [];
    }
}

class Id {
    constructor() {
        this.codigo = 0;
        this.statements = [];
        this.title = new Title();
        this.titleShort = new Titleshort();
        this.graphics = new Graphics();
    }
}

class Graphics {
    constructor() {
        this.diagramAll = "";
    }
}

class Title {
    constructor() {
        this.titleEnglish = "";
        this.titlePortuguese = "";
        this.titleSpanish = "";
    }
}

class Titleshort {
    constructor() {
        this.titleShortEnglish = "";
        this.titleShortPortuguese = "";
        this.titleShortSpanish = "";
    }
}

class Row {
    constructor() {
        this.descriptionEnglish = "";
        this.descriptionSpanish = "";
        this.descriptionPortuguese = "";
        this.titleEnglish = "";
        this.titleSpanish = "";
        this.titlePortuguese = "";
        this.clase = "";
    }
}

class Table {
    constructor() {
        this.rows = [];
        this.tablaTextSpanish = "";
        this.tablaTextEnglish = "";
        this.tablaTextPortuguese = "";
    }
}

class Statement {
    constructor() {
        this.orden = 0;
        this.noTakesTo = null;
        this.statementText = new Statementtext();
        this.yesTakesTo = null;
        this.dontTakesTo = null;
        this.tables = [];
        this.appendixA = new Appendixa();
        this.appendixB = new Appendixb();
        this.referenceA = new Referencea();
        this.referenceB = new Referenceb();
        this.referenceC = new Referencec();
        this.referenceD = new Referenced();
        this.referenceE = new Referencee();
        this.referenceF = new Referencef();
        this.referenceG = new Referenceg();
        this.referenceH = new Referenceh();
        this.referenceI = new Referencei();
        this.referenceJ = new Referencej();
        this.referenceK = new Referencek();
        this.referenceL = new Referencel();
        this.referenceM = new Referencem();
        this.referenceN = new Referencen();
        this.referenceO = new Referenceo();
        this.referenceP = new Referencep();
        this.referenceQ = new Referenceq();
        this.referenceR = new Referencer();
        this.referenceS = new References();
        this.referenceT = new Referencet();
        this.referenceU = new Referenceu();
        this.referenceV = new Referencev();
        this.referenceW = new Referencew();
        this.referenceX = new Referencex();
        this.referenceY = new Referencey();
        this.referenceZ = new Referencez();
    }
}

class Referencea {
    constructor() {
        this.referenceAtextEnglish = "";
        this.referenceAtextPortuguese = "";
        this.referenceAtextSpanish = "";
    }
}

class Referenceb {
    constructor() {
        this.referenceBtextEnglish = "";
        this.referenceBtextPortuguese = "";
        this.referenceBtextSpanish = "";
    }
}

class Statementtext {
    constructor() {
        this.statementTextEnglish = "";
        this.statementTextPortuguese = "";
        this.statementTextSpanish = "";
    }
}

class Appendixa {
    constructor() {
        this.appendixATextEnglish = "";
        this.appendixATextPortuguese = "";
        this.appendixATextSpanish = "";
    }
}


class Referencec {
    constructor() {
        this.referenceCtextEnglish = "";
        this.referenceCtextPortuguese = "";
        this.referenceCtextSpanish = "";
    }
}

class Referenced {
    constructor() {
        this.referenceDtextEnglish = "";
        this.referenceDtextPortuguese = "";
        this.referenceDtextSpanish = "";
    }
}

class Referencee {
    constructor() {
        this.referenceEtextEnglish = "";
        this.referenceEtextPortuguese = "";
        this.referenceEtextSpanish = "";
    }
}

class Referencef {
    constructor() {
        this.referenceFtextEnglish = "";
        this.referenceFtextPortuguese = "";
        this.referenceFtextSpanish = "";
    }
}

class Referenceg {
    constructor() {
        this.referenceGtextEnglish = "";
        this.referenceGtextPortuguese = "";
        this.referenceGtextSpanish = "";
    }
}

class Referenceh {
    constructor() {
        this.referenceHtextEnglish = "";
        this.referenceHtextPortuguese = "";
        this.referenceHtextSpanish = "";
    }
}

class Referencei {
    constructor() {
        this.referenceItextEnglish = "";
        this.referenceItextPortuguese = "";
        this.referenceItextSpanish = "";
    }
}

class Referencej {
    constructor() {
        this.referenceJtextEnglish = "";
        this.referenceJtextPortuguese = "";
        this.referenceJtextSpanish = "";
    }
}

class Referencek {
    constructor() {
        this.referenceKtextEnglish = "";
        this.referenceKtextPortuguese = "";
        this.referenceKtextSpanish = "";
    }
}

class Referencel {
    constructor() {
        this.referenceLtextEnglish = "";
        this.referenceLtextPortuguese = "";
        this.referenceLtextSpanish = "";
    }
}

class Referencem {
    constructor() {
        this.referenceMtextEnglish = "";
        this.referenceMtextPortuguese = "";
        this.referenceMtextSpanish = "";
    }
}

class Referencen {
    constructor() {
        this.referenceNtextEnglish = "";
        this.referenceNtextPortuguese = "";
        this.referenceNtextSpanish = "";
    }
}

class Referenceo {
    constructor() {
        this.referenceOtextEnglish = "";
        this.referenceOtextPortuguese = "";
        this.referenceOtextSpanish = "";
    }
}

class Referencep {
    constructor() {
        this.referencePtextEnglish = "";
        this.referencePtextPortuguese = "";
        this.referencePtextSpanish = "";
    }
}

class Referenceq {
    constructor() {
        this.referenceQtextEnglish = "";
        this.referenceQtextPortuguese = "";
        this.referenceQtextSpanish = "";
    }
}

class Referencer {
    constructor() {
        this.referenceRtextEnglish = "";
        this.referenceRtextPortuguese = "";
        this.referenceRtextSpanish = "";
    }
}

class References {
    constructor() {
        this.referenceStextEnglish = "";
        this.referenceStextPortuguese = "";
        this.referenceStextSpanish = "";
    }
}

class Referencet {
    constructor() {
        this.referenceTtextEnglish = "";
        this.referenceTtextPortuguese = "";
        this.referenceTtextSpanish = "";
    }
}

class Referenceu {
    constructor() {
        this.referenceUtextEnglish = "";
        this.referenceUtextPortuguese = "";
        this.referenceUtextSpanish = "";
    }
}

class Referencev {
    constructor() {
        this.referenceVtextEnglish = "";
        this.referenceVtextPortuguese = "";
        this.referenceVtextSpanish = "";
    }
}

class Referencew {
    constructor() {
        this.referenceWtextEnglish = "";
        this.referenceWtextPortuguese = "";
        this.referenceWtextSpanish = "";
    }
}

class Referencex {
    constructor() {
        this.referenceXtextEnglish = "";
        this.referenceXtextPortuguese = "";
        this.referenceXtextSpanish = "";
    }
}

class Referencey {
    constructor() {
        this.referenceYtextEnglish = "";
        this.referenceYtextPortuguese = "";
        this.referenceYtextSpanish = "";
    }
}

class Referencez {
    constructor() {
        this.referenceZtextEnglish = "";
        this.referenceZtextPortuguese = "";
        this.referenceZtextSpanish = "";
    }
}
