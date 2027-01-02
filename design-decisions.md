# Design decisions

This document records deliberate choices in uml4net that can look surprising at first. Each one gives the reason
and, where applicable, the issue that discusses it.

## Object model (`uml4net`)

### Single-valued composite properties are `IContainerList<T>`

A composite property is generated as `IContainerList<T>` even when its upper bound is 1. Examples are
`Constraint::specification [1..1]` and `Property::defaultValue [0..1]`; 86 properties in all.

`ContainerList<T>` is what sets the owner of an element that is added to it. Owner ends (#432), the readers, the
writers and the reference closure all handle containment through this one type. A separate single-valued type would
need a second ownership mechanism, and changing it now would break the API of 86 properties.

The list of a single-valued composite enforces the upper bound: adding a second value throws an
`InvalidOperationException` that names the property. A document that repeats the value is reported by the reader, an
`XmiReadException` in strict mode, an error log otherwise, and the first value is kept (#480).

### An element is owned by one container, and can be in several of its composite lists

Adding an element to a composite list of another container moves it: it is removed from every composite list of its
previous container, and the owner end of the list it leaves is cleared. This follows UML, where an element has at most
one owner, and matches EMF (#492).

A composite property can subset another one of the same owner, for example `Operation::precondition` subsets
`Namespace::ownedRule` and `Activity::structuredNode` subsets `Activity::node`. The element is then in both lists, as a
reader builds it. Removing it from one of them keeps it owned by the container; only when no list of the container
holds it any more are its owner and owner end cleared.

Every member of `ContainerList<T>` maintains the containment, including the non-generic `IList` members.

### `UnlimitedNatural` is a `string`

Values of type `UnlimitedNatural`, such as `LiteralUnlimitedNatural::value` and `MultiplicityElement::upper`, are
strings, with `"*"` for unlimited. The string keeps the XMI representation, so a value is written exactly as it was
read.

For calculations, the extension methods return an `int`. `QueryUpperValue()`, for example, returns `int.MaxValue`
for `*`.

The typed tagged values of a stereotype application follow that convention: an `UnlimitedNatural` tagged value is an
`int`, with `int.MaxValue` for `*` (#465).

### `ExtensionEnd::lower` is an `int`, not an `int?`

`ExtensionEnd::lower` is `Integer [0..1]` and redefines `MultiplicityElement::lower`. Its OCL is
`if lowerValue = null then 0 else lowerValue.integerValue() endif`, which is null for a lower value that is not a
literal, such as an `OpaqueExpression`. uml4net keeps `IExtensionEnd.Lower` a non-nullable `int` and returns `0`, the
default of an `ExtensionEnd`, in that case, so `Extension::isRequired` is `false` instead of null. The property
redefines a `[1..1]` property, a nullable type would break the generated API (#357), and normal models use a
`LiteralInteger` (#496).

### A redefined property is read through the redefining property, except `Classifier::general`

A generated class implements a redefined property explicitly on the interface of its owner, for example
`IMultiplicityElement.Lower` on `ExtensionEnd`. A derived or read-only redefined property forwards to the redefining
property, so `IMultiplicityElement.Lower` of an `ExtensionEnd` is `ExtensionEnd::lower` (#232). A settable list whose
redefinition narrows the element type throws instead, because a converted copy would silently drop additions.

`Class::superClass` redefines `Classifier::general` but selects the Class parents only (`general()->select(oclIsKindOf(Class))`).
A derived property that is redefined by a property with a narrower element type keeps its own derivation, so
`IClassifier.General` of a `Class` returns every parent, including an `Association` that an `AssociationClass`
specializes, and `IClass.SuperClass` the Classes (#494). This is the only such redefinition in UML 2.5.1.

### `Classifier::useCase` is exposed as `UseCases`

A C# member cannot have the name of its enclosing type (CS0542), and `UseCase` is itself a `Classifier`. When the name
of a property equals the name of the class, the code generator adds an `s` to the property name.

### The opposite ends of non-composite associations are stored independently

The two ends of a non-composite association are separate properties: setting one does not set the other. Examples are
`Association::memberEnd` and `Property::association`, and `ActivityEdge::source` and `ActivityNode::outgoing`.

A model that is read is consistent, because the tools write both ends. A model built in code can be one-sided.
Keeping the ends in sync is tracked in #479.

Owner ends, the opposites of composite properties, are different: they are set on containment (#432).

### Required interfaces follow the specification text, not the OCL

The metamodel's OCL of `Classifier::directlyUsedInterfaces()` selects the Usages of which the Classifier is the
*supplier* and the Interfaces are the *clients*. The specification text describes a required Interface as "the Usage
dependency from a Classifier to an Interface" (clause 10.4.4), and every modeling tool draws it that way. uml4net
follows the text: the used Interfaces are the suppliers of the Usages of which the Classifier is the client, mirroring
`directlyRealizedInterfaces()`. Following the OCL literally would leave `Component::required`, `Port::required` and the
`provided` Interfaces of a conjugated Port empty for such models (#497).

## Writing XMI (`uml4net.xmi`)

### Write as read

Unless Canonical XMI is requested, the writer writes the model as it was read:
- the `xmi:id`s and `xmi:uuid`s are not changed;
- the document-level content is written back: documentation, extensions, MOF tags, stereotype applications, and the
  content captured without being processed.

### Properties in alphabetical order

The properties of an element are written in alphabetical order, not superclass first as in the OMG documents. XMI
2.5.1 rule 9.5.2 2a allows any order under the default schema, and byte-comparability with the OMG documents is not a
goal (#380).

### `xmi:type` on `href` reference elements

A reference to an element of another document is written as `<type xmi:type="uml:Class" href="..."/>`. Rule 9.5.2 2c
leaves `xmi:type` out of a reference element, but the Eclipse UML2 and Enterprise Architect exports, and several OMG
documents (StandardProfile, UMLDI, DD), write it. An EMF-based tool needs it to create the proxy of a reference typed
by an abstract metaclass (#380).

### Owner ends are not written

The opposite of a composite property, such as `Type::package` or `Property::class`, is implied by the nesting of the
XML elements. It is not written, as XMI 2.5.1 clause 9 prescribes and the OMG documents do (#380). On reading, it is
set from the nesting (#432).

### `xmi:documentation` and `xmi:extension` in lowercase

Inside `xmi:XMI`, in model elements and in the documentation, the lowercase elements are written, with their
`xmi:type`. XMI 2.5.1 clause 7.5.3 reserves the uppercase forms for the root element of a document (#377).

### `exporterID` is kept

Enterprise Architect writes `exporterID` in the documentation of every export. It is not part of the XMI 2.5.1
Documentation class, but it is read and written back so that the documentation of an Enterprise Architect model
survives a read-write cycle (#379).

### Unprocessed content is captured as raw XML

Document-level content that uml4net does not model, such as UML Diagram Interchange, is captured verbatim and written
back unchanged (#370, #466). A typed Diagram Interchange model is #470.

### Stereotype applications are regenerated

Stereotype applications are resolved against their profile and written from that resolved state, so that an
application created or changed in code is written. A tagged value that cannot be typed is written as it was read
(#465).

## Comparing models (`uml4net.Extensions.Comparison`)

### `xmi:id` is overruled for elements without a name

Elements are matched on `xmi:id` first. Some tools give unnamed elements, such as comments, generalizations and
constraints, an `xmi:id` that is based on their position, so that it moves to another element when one is inserted. For
unnamed elements the content therefore wins when the same owner has a better counterpart: one with the same general
classifier, comment text or constraint text. For named elements the `xmi:id` always wins (#554).

### Root packages are paired on their own rules

Everything below a root is matched through its owner, so an unmatched root would turn the whole model into removed and
added elements. A root `Package` can match a root `Model`, in which case the metaclass is one change, and the one root
that is left on each side is paired even when the names differ, provided that it is the first of its model: the others are
of documents that the model refers to, and a library that replaces another one is not a renamed one. Qualified names are compared from below the root. Root
elements that are not a package, which XMI allows, are matched like the elements of an owner (#554).

### A reference that cannot be resolved is not a change

Two unresolved references with the same `href` are equal, and a reference on one side with none on the other is a change.
In all other cases it is not known whether both refer to the same element: these are listed apart as references that
could not be compared, and are not counted as changes. The same goes for an element that the other model may hold in a
document that was not found: one that was read from another document than its owner, or that has the `xmi:id` that the
reference ends with. Other elements next to such a reference are reported as added or removed (#554).

### A tagged value can refer to a stereotype application

Profiles such as those of MagicDraw have tagged values that hold the `xmi:id` of another stereotype application. That
application is the same one when it extends the same element and is paired with it there, so that other ids are not a
change (#554).

### `importedMember` and `inheritedMember` are not compared

When derived properties are compared, `Namespace::importedMember` and `Classifier::inheritedMember` are left out. They
repeat the members of imported packages and general classifiers, whose own changes are reported, and they are not
computable for packages that import each other or for a cyclic generalization (#554).

### One end of an association of the metamodel is compared

A link such as `Association::memberEnd` with `Property::association` is in the model twice. It is compared as the value
of the end that says most, so that a change is reported once. The other end is compared only for what the first can not
tell: a reference to an element outside the compared model, or one that cannot be resolved (#554).

## Conformance

### XML Schema validity is not a requirement

The documents that are read and written are not validated against the XMI XML Schema. Neither the OMG documents nor
the tool exports are all schema-valid, and no reader validates them either. A finding that concerns only the schema
is not a defect (decision of 2026-09-28).

### XMI differences are not supported

`xmi:difference` elements (Add, Replace, Delete) are skipped with an information log. They are an optional
compliance point, no sample document uses them, and the example of the specification is inconsistent (#384).

## Dependencies

### `Microsoft.Extensions.Logging.Abstractions` is kept at a low floor

`Microsoft.Extensions.Logging.Abstractions` is referenced at 6.0.0 so that uml4net does not force its users to
upgrade their Microsoft.Extensions stack. NuGet unifies to the highest version in the consumer's graph. Dependabot
updates the other NuGet packages and ignores this one (`.github/dependabot.yml`, #477, #550).
