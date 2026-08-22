using System;
using System.Collections.Generic;
using System.Text;

namespace Thruster.IoC.Exceptions;

public class InvalidConfigurationException(string message) : Exception(message) { }