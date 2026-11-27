using lb1.Interfaces;
using lb1.Parsers;
using System;
using System.Collections.Generic;
using System.Text;

namespace lb1.Patterns
{
    public abstract class ParserFactory
    {
        public abstract ITransactionParser CreateParser();

        public string GetParserName()
        {
            ITransactionParser parser = CreateParser();
            return parser.GetType().Name;
        }
    }

    public class CsvParserFactory : ParserFactory
    {
        public override ITransactionParser CreateParser()
        {
            return new CsvTransactionParser();
        }
    }

    public class JsonParserFactory : ParserFactory
    {
        public override ITransactionParser CreateParser()
        {
            return new JsonTransactionParser();
        }
    }

    public class XmlParserFactory : ParserFactory
    {
        public override ITransactionParser CreateParser()
        {
            return new XmlTransactionParser();
        }
    }
}
