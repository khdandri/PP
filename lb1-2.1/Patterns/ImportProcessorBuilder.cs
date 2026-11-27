using lb1.Interfaces;
using lb1.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace lb1.Patterns
{
    public class ImportProcessorBuilder
    {
        private IDataReader? _reader;
        private ITransactionParser? _parser;
        private ITransactionValidator? _validator;
        private ITransactionRepository? _repository;
        private IProgressReporter? _progressReporter;

        public ImportProcessorBuilder WithReader(IDataReader reader)
        {
            _reader = reader ?? throw new ArgumentNullException(nameof(reader));
            return this;
        }

        public ImportProcessorBuilder WithParser(ITransactionParser parser)
        {
            _parser = parser ?? throw new ArgumentNullException(nameof(parser));
            return this;
        }

        public ImportProcessorBuilder WithParserFactory(ParserFactory factory)
        {
            if (factory == null)
                throw new ArgumentNullException(nameof(factory));

            _parser = factory.CreateParser();
            return this;
        }

        public ImportProcessorBuilder WithValidator(ITransactionValidator validator)
        {
            _validator = validator ?? throw new ArgumentNullException(nameof(validator));
            return this;
        }

        public ImportProcessorBuilder WithRepository(ITransactionRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            return this;
        }

        public ImportProcessorBuilder WithProgressReporter(IProgressReporter progressReporter)
        {
            _progressReporter = progressReporter ?? throw new ArgumentNullException(nameof(progressReporter));
            return this;
        }

        public ImportProcessor Build()
        {
            if (_reader == null)
                throw new InvalidOperationException("Необхідно вказати джерело даних (IDataReader) через WithReader().");

            if (_parser == null)
                throw new InvalidOperationException("Необхідно вказати парсер (ITransactionParser) через WithParser() або WithParserFactory().");

            var validator = _validator ?? new TransactionValidator();
            var repository = _repository ?? new InMemoryTransactionRepository();
            var progressReporter = _progressReporter ?? new ConsoleProgressReporter();

            return new ImportProcessor(
                _reader,
                _parser,
                validator,
                repository,
                progressReporter);
        }
    }
}
