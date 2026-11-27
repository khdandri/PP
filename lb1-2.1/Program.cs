using lb1;
using lb1.Interfaces;
using lb1.Models;
using lb1.Parsers;
using lb1.Patterns;
using lb1.Readers;
using lb1.Services;
using System;
using System.IO;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

ITransactionValidator validator = new TransactionValidator();
ITransactionRepository repository = new InMemoryTransactionRepository();
IProgressReporter progressReporter = new ConsoleProgressReporter();


Console.WriteLine("---------- СЦЕНАРІЙ 1: CSV з локального диска ----------");

string csvFilePath = "transactions.csv";
File.WriteAllText(csvFilePath,
"""
Id,Amount,Date,Currency
TX-001,150.50,2026-05-01,USD
TX-002,-40.00,2026-05-02,EUR
TX-003,320.00,2026-05-03,UAH
""");

IDataReader csvFileReader = new FileReader(csvFilePath);
ITransactionParser csvParser = new CsvTransactionParser();
IImportSummaryWriter csvSummaryWriter = new FileImportSummaryWriter("report_csv.txt");

var csvProcessor = new ImportProcessor(
    csvFileReader,
    csvParser,
    validator,
    repository,
    progressReporter);

ImportResult csvResult = csvProcessor.Process();
csvSummaryWriter.WriteSummary(csvResult);


Console.WriteLine("---------- СЦЕНАРІЙ 2: JSON із потоку (Stream) ----------");

string jsonContent =
"""
[
  { "Id": "TX-101", "Amount": 999.99, "Date": "2026-05-04", "Currency": "USD" },
  { "Id": "TX-102", "Amount": 0, "Date": "2026-05-05", "Currency": "EUR" }
]
""";

using var memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(jsonContent));

IDataReader streamReader = new NetworkStreamReader(memoryStream);
ITransactionParser jsonParser = new JsonTransactionParser();
IImportSummaryWriter jsonSummaryWriter = new FileImportSummaryWriter("report_json.txt");

var jsonProcessor = new ImportProcessor(
    streamReader,
    jsonParser,
    validator,
    repository,
    progressReporter);

ImportResult jsonResult = jsonProcessor.Process();
jsonSummaryWriter.WriteSummary(jsonResult);



Console.WriteLine("---------- СЦЕНАРІЙ 3: XML з локального диска ----------");

string xmlFilePath = "D:\\university\\PP\\lb1\\transactions.xml";

IDataReader xmlFileReader = new FileReader(xmlFilePath);
ITransactionParser xmlParser = new XmlTransactionParser();
IImportSummaryWriter xmlSummaryWriter = new FileImportSummaryWriter("report_xml.txt");

var xmlProcessor = new ImportProcessor(
    xmlFileReader,
    xmlParser,
    validator,
    repository,
    progressReporter);

ImportResult xmlResult = xmlProcessor.Process();
xmlSummaryWriter.WriteSummary(xmlResult);


Console.WriteLine("---------- УСІ ЗБЕРЕЖЕНІ ВАЛІДНІ ТРАНЗАКЦІЇ В БАЗІ ----------");
foreach (var tx in repository.GetAll())
{
    Console.WriteLine(tx);
}

// ЛБ2
Console.WriteLine("\\------------------- ЛБ2 ------------------\\");
var config = ImportConfiguration.Instance;
config.MinTransactionAmount = 0m;
config.DefaultReportFilePath = "report_from_singleton.txt";

string csvPath = "transactions_patterns.csv";
File.WriteAllText(csvPath,
"""
Id,Amount,Date,Currency
TX-301,250.00,2026-05-10,USD
TX-302,-15.00,2026-05-11,EUR
TX-303,500.00,2026-05-12,UAH
""");

ParserFactory parserFactory = new CsvParserFactory();
ITransactionParser parser = parserFactory.CreateParser();
Console.WriteLine($"Створено парсер через фабрику: {parserFactory.GetParserName()}");

ITransactionRepository patternRepository = new InMemoryTransactionRepository();

ImportProcessor processor = new ImportProcessorBuilder()
    .WithReader(new FileReader(csvPath))
    .WithParser(parser)
    .WithValidator(new TransactionValidator())
    .WithRepository(patternRepository)
    .WithProgressReporter(new ConsoleProgressReporter())
    .Build();

ImportResult result = processor.Process();

IImportSummaryWriter summaryWriter = new FileImportSummaryWriter(config.DefaultReportFilePath);
summaryWriter.WriteSummary(result);

Console.WriteLine("Збережені валідні транзакції:");
foreach (var tx in patternRepository.GetAll())
{
    Console.WriteLine($" - {tx}");
}